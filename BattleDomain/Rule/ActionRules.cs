using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using UnoChessShared.BattleDomain.BoardSquare;
using UnoChessShared.BattleDomain.Enums;
using UnoChessShared.BattleDomain.Model;
using UnoChessShared.BattleDomain.Spec;

namespace UnoChessShared.BattleDomain.Rule
{
    /// <summary>
    /// A stateless rule service that judges move, summon and swap actions, shared by server validation and client highlights.
    /// </summary>
    public static class ActionRules
    {
        public static ImmutableArray<PieceType> SummonableTypes { get; } =
            ImmutableArray.Create(
                PieceType.Queen,
                PieceType.Rook,
                PieceType.Bishop,
                PieceType.Knight,
                PieceType.Pawn
            );

        /// <summary>
        /// Legal destinations of the player's piece.
        /// </summary>
        public static IReadOnlyList<MoveCandidate> GetLegalMoves(MoveContext context, int pieceId)
        {
            var piece = context.Board.GetById(pieceId);
            var isMovable =
                piece != null
                && piece.Owner == context.Player
                && !context.LockedPieceIds.Contains(pieceId);
            if (!isMovable)
                return Array.Empty<MoveCandidate>();
            return ChessRules.GetMoveTargets(
                context.Board,
                piece,
                context.Constraints,
                context.EnPassant
            );
        }

        public static CommandRejection ValidateMove(
            MoveContext context,
            int pieceId,
            int to,
            out MoveCandidate move
        )
        {
            move = null;
            var piece = context.Board.GetById(pieceId);
            if (piece == null)
                return CommandRejection.PieceNotFound;
            if (piece.Owner != context.Player)
                return CommandRejection.NotYourPiece;
            if (context.LockedPieceIds.Contains(pieceId))
                return CommandRejection.PieceAlreadyMoved;

            var candidates = ChessRules.GetMoveTargets(
                context.Board,
                piece,
                context.Constraints,
                context.EnPassant
            );
            if (!TryFindCandidate(candidates, to, out move))
                return CommandRejection.IllegalMove;
            return CommandRejection.None;
        }

        public static bool HasAnyLegalMove(MoveContext context) =>
            context.Board.BoardPieces.Any(p =>
                p.Owner == context.Player && GetLegalMoves(context, p.Id).Count > 0
            );

        public static CommandRejection ValidateSummon(
            BoardState board,
            ConstraintSpec constraints,
            PlayerColor player,
            PieceType type,
            int square
        )
        {
            if (type == PieceType.King)
                return CommandRejection.KingCannotBeSummoned;
            if (!SummonableTypes.Contains(type))
                return CommandRejection.UnknownPieceType;
            if (!SquareIndex.IsValid(square))
                return CommandRejection.InvalidSquare;
            var isInHomeZone = BoardZones.IsHomeZoneRank(
                player,
                SquareIndex.Rank(square),
                constraints.HomeRanks
            );
            if (!isInHomeZone)
                return CommandRejection.OutsideHomeZone;
            if (!board.IsEmpty(square))
                return CommandRejection.SquareOccupied;
            if (!constraints.IsWithinLimit(type, board.Count(player, type) + 1))
                return CommandRejection.OwnershipLimitReached;
            return CommandRejection.None;
        }

        public static bool HasAnyLegalSummon(
            BoardState board,
            ConstraintSpec constraints,
            PlayerColor player
        ) =>
            SummonableTypes.Any(type =>
                Enumerable
                    .Range(0, SquareIndex.Count)
                    .Any(square =>
                        ValidateSummon(board, constraints, player, type, square)
                        == CommandRejection.None
                    )
            );

        public static CommandRejection ValidateSwap(
            BoardState board,
            ConstraintSpec constraints,
            PlayerColor player,
            int myPieceId,
            int theirPieceId
        )
        {
            var mine = board.GetById(myPieceId);
            var theirs = board.GetById(theirPieceId);
            if (mine == null || theirs == null)
                return CommandRejection.PieceNotFound;
            if (mine.Owner != player)
                return CommandRejection.MyPieceNotYours;
            if (theirs.Owner != player.Opponent())
                return CommandRejection.TheirPieceNotOpponents;
            if (mine.Type == PieceType.King || theirs.Type == PieceType.King)
                return CommandRejection.KingCannotBeSwapped;
            if (!IsSwapWithinLimits(board, constraints, mine, theirs))
                return CommandRejection.SwapBreaksOwnershipLimit;
            return CommandRejection.None;
        }

        public static bool HasAnyLegalSwap(
            BoardState board,
            ConstraintSpec constraints,
            PlayerColor player
        )
        {
            var mine = board.BoardPieces.Where(p => p.Owner == player).ToList();
            var theirs = board.BoardPieces.Where(p => p.Owner == player.Opponent()).ToList();
            return mine.Any(a =>
                theirs.Any(b =>
                    ValidateSwap(board, constraints, player, a.Id, b.Id) == CommandRejection.None
                )
            );
        }

        internal static ImmutableArray<BoardOp> BuildMoveOps(
            BoardState board,
            PieceSnapshot piece,
            MoveCandidate move
        )
        {
            var ops = ImmutableArray.CreateBuilder<BoardOp>();
            if (move.CapturedPieceId != PieceIds.None)
                ops.Add(BoardOps.Remove(board.GetById(move.CapturedPieceId)));
            ops.Add(BoardOps.Move(piece, move.To));
            if (move.IsCastling)
            {
                var rook = board.GetById(move.CastlingRookId);
                ops.Add(BoardOps.Move(rook, move.CastlingRookTo));
            }
            return ops.ToImmutable();
        }

        public static IEnumerable<int> MovedPieceIds(ImmutableArray<BoardOp> ops) =>
            ops.Where(op => op.Type == BoardOpType.Move).Select(op => op.PieceId);

        internal static ImmutableArray<BoardOp> BuildSummonOps(
            int pieceId,
            PieceType type,
            PlayerColor owner,
            int square
        ) => ImmutableArray.Create(BoardOps.Summon(pieceId, type, owner, square));

        internal static ImmutableArray<BoardOp> BuildPromotionOps(
            PieceSnapshot pawn,
            PieceType type
        ) => ImmutableArray.Create(BoardOps.ChangeType(pawn, type));

        internal static ImmutableArray<BoardOp> BuildSwapOps(
            PieceSnapshot mine,
            PieceSnapshot theirs
        ) =>
            ImmutableArray.Create(
                BoardOps.Swap(mine, theirs),
                BoardOps.ChangeOwner(mine with { Square = theirs.Square }, theirs.Owner),
                BoardOps.ChangeOwner(theirs with { Square = mine.Square }, mine.Owner)
            );

        /// <summary>
        /// Finds the pawn that an action's ops left on its owner's promotion rank.
        /// Returns that pawn's id, or <see cref="PieceIds.None"/> when there is none.
        /// </summary>
        internal static int FindPromotingPawn(BoardState board, ImmutableArray<BoardOp> ops)
        {
            var touchedIds = ops.SelectMany(op => new[] { op.PieceId, op.OtherPieceId })
                .Where(id => id != PieceIds.None)
                .Distinct();
            foreach (var id in touchedIds)
            {
                var piece = board.GetById(id);
                var isPawnOnPromotionRank =
                    piece != null
                    && piece.Type == PieceType.Pawn
                    && SquareIndex.Rank(piece.Square) == BoardZones.PromotionRank(piece.Owner);
                if (isPawnOnPromotionRank)
                    return id;
            }
            return PieceIds.None;
        }

        public static IReadOnlyCollection<int> LockedPieceIds(
            bool isUniquePerPiece,
            IReadOnlyCollection<int> movedPieceIds
        ) => isUniquePerPiece ? movedPieceIds : Array.Empty<int>();

        private static bool TryFindCandidate(
            IReadOnlyList<MoveCandidate> candidates,
            int to,
            out MoveCandidate move
        )
        {
            foreach (var candidate in candidates)
            {
                if (candidate.To != to)
                    continue;
                move = candidate;
                return true;
            }
            move = null;
            return false;
        }

        private static bool IsSwapWithinLimits(
            BoardState board,
            ConstraintSpec constraints,
            PieceSnapshot mine,
            PieceSnapshot theirs
        )
        {
            if (mine.Type == theirs.Type)
                return true;
            var myCountOfTheirTypeAfter = board.Count(mine.Owner, theirs.Type) + 1;
            var theirCountOfMyTypeAfter = board.Count(theirs.Owner, mine.Type) + 1;
            return constraints.IsWithinLimit(theirs.Type, myCountOfTheirTypeAfter)
                && constraints.IsWithinLimit(mine.Type, theirCountOfMyTypeAfter);
        }
    }
}
