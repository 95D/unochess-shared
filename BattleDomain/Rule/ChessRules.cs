using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using UnoChessShared.BattleDomain.BoardSquare;
using UnoChessShared.BattleDomain.Enums;
using UnoChessShared.BattleDomain.Model;
using UnoChessShared.BattleDomain.Spec;

namespace UnoChessShared.BattleDomain.Rule
{
    /// <summary>
    /// A stateless chess movement rule service (move candidates, castling, en passant, promotion) behind ActionRules.
    /// </summary>
    public static class ChessRules
    {
        public static ImmutableArray<PieceType> PromotionTypes { get; } =
            ImmutableArray.Create(
                PieceType.Queen,
                PieceType.Rook,
                PieceType.Bishop,
                PieceType.Knight
            );

        private static readonly (int df, int dr)[] KnightSteps =
        {
            (1, 2),
            (2, 1),
            (2, -1),
            (1, -2),
            (-1, -2),
            (-2, -1),
            (-2, 1),
            (-1, 2),
        };
        private static readonly (int df, int dr)[] KingSteps =
        {
            (1, 0),
            (1, 1),
            (0, 1),
            (-1, 1),
            (-1, 0),
            (-1, -1),
            (0, -1),
            (1, -1),
        };
        private static readonly (int df, int dr)[] RookDirs = { (1, 0), (-1, 0), (0, 1), (0, -1) };
        private static readonly (int df, int dr)[] BishopDirs =
        {
            (1, 1),
            (1, -1),
            (-1, 1),
            (-1, -1),
        };

        /// <summary>
        /// The en passant target left by the opponent's previous ops: their last move, if it advanced a pawn two squares and the pawn still stands there.
        /// </summary>
        public static EnPassantInfo FindEnPassant(
            BoardState board,
            ImmutableArray<BoardOp> opponentPreviousOps
        )
        {
            for (var i = opponentPreviousOps.Length - 1; i >= 0; i--)
            {
                var op = opponentPreviousOps[i];
                if (op.Type != BoardOpType.Move)
                    continue;
                var pawn = board.GetById(op.PieceId);
                if (pawn == null || pawn.Type != PieceType.Pawn || pawn.Square != op.After.Square)
                    return EnPassantInfo.None;
                var file = SquareIndex.File(op.Before.Square);
                var fromRank = SquareIndex.Rank(op.Before.Square);
                var toRank = SquareIndex.Rank(op.After.Square);
                if (SquareIndex.File(op.After.Square) != file || Math.Abs(toRank - fromRank) != 2)
                    return EnPassantInfo.None;
                return new EnPassantInfo(SquareIndex.Of(file, (fromRank + toRank) / 2), pawn.Id);
            }
            return EnPassantInfo.None;
        }

        /// <summary>
        /// Raw move targets of the piece, before ownership and locked pieces are applied; clients use ActionRules.GetLegalMoves.
        /// </summary>
        /// <param name="enPassant">The turn's en passant target; ignored when the constraints disable en passant.</param>
        internal static IReadOnlyList<MoveCandidate> GetMoveTargets(
            BoardState board,
            PieceSnapshot piece,
            ConstraintSpec constraints,
            EnPassantInfo enPassant
        )
        {
            var result = new List<MoveCandidate>();

            switch (piece.Type)
            {
                case PieceType.Knight:
                    AddSteps(board, piece, KnightSteps, result);
                    break;
                case PieceType.King:
                    AddSteps(board, piece, KingSteps, result);
                    if (constraints.IsCastlingEnabled)
                        AddCastling(board, piece, result);
                    break;
                case PieceType.Rook:
                    AddSlides(board, piece, RookDirs, result);
                    break;
                case PieceType.Bishop:
                    AddSlides(board, piece, BishopDirs, result);
                    break;
                case PieceType.Queen:
                    AddSlides(board, piece, RookDirs, result);
                    AddSlides(board, piece, BishopDirs, result);
                    break;
                case PieceType.Pawn:
                    var allowedEnPassant = constraints.IsEnPassantEnabled
                        ? enPassant
                        : EnPassantInfo.None;
                    AddPawnMoves(board, piece, allowedEnPassant, result);
                    break;
            }
            return result;
        }

        private static void AddSteps(
            BoardState board,
            PieceSnapshot piece,
            (int df, int dr)[] steps,
            List<MoveCandidate> result
        )
        {
            var f0 = SquareIndex.File(piece.Square);
            var r0 = SquareIndex.Rank(piece.Square);
            foreach (var (df, dr) in steps)
            {
                var f = f0 + df;
                var r = r0 + dr;
                if (!SquareIndex.IsInBounds(f, r))
                    continue;
                AddTargetIfReachable(board, piece, SquareIndex.Of(f, r), result);
            }
        }

        private static void AddSlides(
            BoardState board,
            PieceSnapshot piece,
            (int df, int dr)[] dirs,
            List<MoveCandidate> result
        )
        {
            var f0 = SquareIndex.File(piece.Square);
            var r0 = SquareIndex.Rank(piece.Square);
            foreach (var (df, dr) in dirs)
            {
                for (int f = f0 + df, r = r0 + dr; SquareIndex.IsInBounds(f, r); f += df, r += dr)
                {
                    var square = SquareIndex.Of(f, r);
                    AddTargetIfReachable(board, piece, square, result);
                    if (!board.IsEmpty(square))
                        break;
                }
            }
        }

        private static void AddTargetIfReachable(
            BoardState board,
            PieceSnapshot piece,
            int square,
            List<MoveCandidate> result
        )
        {
            var occupant = board.GetBySquare(square);
            if (occupant == null)
                result.Add(new MoveCandidate(square));
            else if (occupant.Owner != piece.Owner)
                result.Add(new MoveCandidate(square, occupant.Id));
        }

        private static void AddPawnMoves(
            BoardState board,
            PieceSnapshot pawn,
            EnPassantInfo enPassant,
            List<MoveCandidate> result
        )
        {
            AddPawnAdvances(board, pawn, result);
            AddPawnCaptures(board, pawn, enPassant, result);
        }

        /// <summary>
        /// Adds the one-square advance and, from the starting rank, the two-square advance through empty squares.
        /// </summary>
        private static void AddPawnAdvances(
            BoardState board,
            PieceSnapshot pawn,
            List<MoveCandidate> result
        )
        {
            var dir = BoardZones.PawnDirection(pawn.Owner);
            var f0 = SquareIndex.File(pawn.Square);
            var r0 = SquareIndex.Rank(pawn.Square);
            var r1 = r0 + dir;
            var isOneStepOpen =
                SquareIndex.IsInBounds(f0, r1) && board.IsEmpty(SquareIndex.Of(f0, r1));
            if (!isOneStepOpen)
                return;
            result.Add(
                new MoveCandidate(
                    SquareIndex.Of(f0, r1),
                    IsPromotion: r1 == BoardZones.PromotionRank(pawn.Owner)
                )
            );

            var r2 = r0 + dir * 2;
            var canDoubleStep =
                !pawn.HasMoved
                && r0 == BoardZones.PawnStartRank(pawn.Owner)
                && SquareIndex.IsInBounds(f0, r2)
                && board.IsEmpty(SquareIndex.Of(f0, r2));
            if (canDoubleStep)
                result.Add(new MoveCandidate(SquareIndex.Of(f0, r2)));
        }

        private static void AddPawnCaptures(
            BoardState board,
            PieceSnapshot pawn,
            EnPassantInfo enPassant,
            List<MoveCandidate> result
        )
        {
            var f0 = SquareIndex.File(pawn.Square);
            var r1 = SquareIndex.Rank(pawn.Square) + BoardZones.PawnDirection(pawn.Owner);
            foreach (var df in new[] { -1, 1 })
            {
                var f = f0 + df;
                if (!SquareIndex.IsInBounds(f, r1))
                    continue;
                var square = SquareIndex.Of(f, r1);
                var occupant = board.GetBySquare(square);
                if (occupant == null)
                    AddEnPassantCaptureIfAny(board, pawn, enPassant, square, result);
                else if (occupant.Owner != pawn.Owner)
                    result.Add(
                        new MoveCandidate(
                            square,
                            occupant.Id,
                            IsPromotion: r1 == BoardZones.PromotionRank(pawn.Owner)
                        )
                    );
            }
        }

        /// <summary>
        /// Adds the en passant capture onto the empty diagonal square if it is the target and the skipped pawn is still an enemy pawn.
        /// </summary>
        private static void AddEnPassantCaptureIfAny(
            BoardState board,
            PieceSnapshot pawn,
            EnPassantInfo enPassant,
            int square,
            List<MoveCandidate> result
        )
        {
            if (!enPassant.HasTarget || enPassant.TargetSquare != square)
                return;
            var victim = board.GetById(enPassant.PawnId);
            var besideSquare = SquareIndex.Of(
                SquareIndex.File(square),
                SquareIndex.Rank(pawn.Square)
            );
            var isCapturableEnemyPawn =
                victim != null
                && victim.Owner != pawn.Owner
                && victim.Type == PieceType.Pawn
                && victim.Square == besideSquare;
            if (isCapturableEnemyPawn)
                result.Add(new MoveCandidate(square, victim.Id, IsEnPassant: true));
        }

        /// <summary>
        /// Adds castling moves. Checks only that the king and rook have never moved and that the squares between them are empty.
        /// UnoChess has no check (capturing the king wins), so the king may castle out of, through or into an attacked square.
        /// </summary>
        private static void AddCastling(
            BoardState board,
            PieceSnapshot king,
            List<MoveCandidate> result
        )
        {
            if (king.HasMoved)
                return;
            var backRank = BoardZones.BackRank(king.Owner);
            if (king.Square != SquareIndex.Of(SquareIndex.FileE, backRank))
                return;

            AddKingsideCastlingIfOpen(board, king, backRank, result);
            AddQueensideCastlingIfOpen(board, king, backRank, result);
        }

        private static void AddKingsideCastlingIfOpen(
            BoardState board,
            PieceSnapshot king,
            int backRank,
            List<MoveCandidate> result
        ) =>
            AddCastlingIfOpen(
                board,
                king,
                backRank,
                rookFile: SquareIndex.FileH,
                kingToFile: SquareIndex.FileG,
                rookToFile: SquareIndex.FileF,
                between: new[] { SquareIndex.FileF, SquareIndex.FileG },
                result
            );

        private static void AddQueensideCastlingIfOpen(
            BoardState board,
            PieceSnapshot king,
            int backRank,
            List<MoveCandidate> result
        ) =>
            AddCastlingIfOpen(
                board,
                king,
                backRank,
                rookFile: SquareIndex.FileA,
                kingToFile: SquareIndex.FileC,
                rookToFile: SquareIndex.FileD,
                between: new[] { SquareIndex.FileB, SquareIndex.FileC, SquareIndex.FileD },
                result
            );

        private static void AddCastlingIfOpen(
            BoardState board,
            PieceSnapshot king,
            int rank,
            int rookFile,
            int kingToFile,
            int rookToFile,
            int[] between,
            List<MoveCandidate> result
        )
        {
            var rook = board.GetBySquare(SquareIndex.Of(rookFile, rank));
            var isUnmovedOwnRook =
                rook != null
                && rook.Type == PieceType.Rook
                && rook.Owner == king.Owner
                && !rook.HasMoved;
            if (!isUnmovedOwnRook)
                return;
            foreach (var f in between)
                if (!board.IsEmpty(SquareIndex.Of(f, rank)))
                    return;

            result.Add(
                new MoveCandidate(
                    SquareIndex.Of(kingToFile, rank),
                    IsCastling: true,
                    CastlingRookId: rook.Id,
                    CastlingRookFrom: rook.Square,
                    CastlingRookTo: SquareIndex.Of(rookToFile, rank)
                )
            );
        }
    }
}
