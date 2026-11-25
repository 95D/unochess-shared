using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using UnoChessShared.BattleDomain.BoardSquare;
using UnoChessShared.BattleDomain.Enums;
using UnoChessShared.Utility.Equality;

namespace UnoChessShared.BattleDomain.Model
{
    /// <summary>
    /// An immutable 8x8 board state; applying board ops returns a new state.
    /// </summary>
    public sealed record BoardState
    {
        /// <summary>
        /// A board with no pieces.
        /// </summary>
        public static BoardState Empty { get; } =
            new BoardState(
                Enumerable.Repeat(PieceIds.None, SquareIndex.Count).ToImmutableArray(),
                ImmutableDictionary<int, PieceSnapshot>.Empty,
                ImmutableDictionary<int, PieceSnapshot>.Empty,
                PieceIds.First
            );

        internal BoardState(
            ImmutableArray<int> squares,
            ImmutableDictionary<int, PieceSnapshot> onBoard,
            ImmutableDictionary<int, PieceSnapshot> captured,
            int nextPieceId
        )
        {
            Squares = squares;
            OnBoard = onBoard;
            Captured = captured;
            NextPieceId = nextPieceId;
        }

        /// <summary>
        /// The id of the piece on each square, or <see cref="PieceIds.None"/>.
        /// </summary>
        internal ImmutableArray<int> Squares { get; }

        internal ImmutableDictionary<int, PieceSnapshot> OnBoard { get; }

        /// <summary>
        /// Captured pieces as they were when captured, off the board (Square = None).
        /// </summary>
        internal ImmutableDictionary<int, PieceSnapshot> Captured { get; }

        /// <summary>
        /// The id a newly summoned piece gets: one past the highest id that has been on the board.
        /// </summary>
        internal int NextPieceId { get; }

        /// <summary>
        /// The pieces on the board in id order, so events and dumps list them the same way every time.
        /// </summary>
        public IEnumerable<PieceSnapshot> BoardPieces => OnBoard.Values.OrderBy(p => p.Id);

        public PieceSnapshot GetBySquare(int square)
        {
            if (!SquareIndex.IsValid(square))
                return null;
            var id = Squares[square];
            return id == PieceIds.None ? null : OnBoard[id];
        }

        public PieceSnapshot GetById(int pieceId, PieceChannel channel = PieceChannel.Board)
        {
            var pieces = channel switch
            {
                PieceChannel.Board => OnBoard,
                PieceChannel.Captured => Captured,
                _ => null,
            };
            return pieces != null && pieces.TryGetValue(pieceId, out var piece) ? piece : null;
        }

        public bool IsEmpty(int square) => GetBySquare(square) == null;

        public int Count(PlayerColor owner, PieceType type) =>
            OnBoard.Values.Count(p => p.Owner == owner && p.Type == type);

        /// <summary>
        /// The state after one op: the piece must be exactly in the op's Before state, and ends in its After state.
        /// </summary>
        public BoardState Apply(BoardOp op) => ApplyAll(new[] { op });

        /// <summary>
        /// The state after the ops in order, built in one pass; each op is checked against the state the earlier ops left, and a failing op throws.
        /// </summary>
        public BoardState ApplyAll(IEnumerable<BoardOp> ops)
        {
            var builder = new BoardStateBuilder(this);
            foreach (var op in ops)
                builder.Apply(op);
            return builder.ToImmutable();
        }

        public static BoardState FromPieces(IEnumerable<PieceSnapshot> pieces) =>
            Empty.ApplyAll(pieces.Select(BoardOps.Restore));

        public static BoardState CreateStandard()
        {
            var back = new[]
            {
                PieceType.Rook,
                PieceType.Knight,
                PieceType.Bishop,
                PieceType.Queen,
                PieceType.King,
                PieceType.Bishop,
                PieceType.Knight,
                PieceType.Rook,
            };
            var ops = new List<BoardOp>();
            var id = PieceIds.First;
            foreach (var owner in new[] { PlayerColor.White, PlayerColor.Black })
            {
                var isWhite = owner == PlayerColor.White;
                var backRank = isWhite ? SquareIndex.FirstRank : SquareIndex.LastRank;
                // Model does not depend on Rule, so this repeats BoardZones.PawnStartRank.
                var pawnRank = isWhite ? SquareIndex.FirstRank + 1 : SquareIndex.LastRank - 1;
                for (var file = 0; file < SquareIndex.Size; file++)
                    ops.Add(
                        BoardOps.Restore(
                            new PieceSnapshot(
                                id++,
                                back[file],
                                owner,
                                SquareIndex.Of(file, backRank),
                                false
                            )
                        )
                    );
                for (var file = 0; file < SquareIndex.Size; file++)
                    ops.Add(
                        BoardOps.Restore(
                            new PieceSnapshot(
                                id++,
                                PieceType.Pawn,
                                owner,
                                SquareIndex.Of(file, pawnRank),
                                false
                            )
                        )
                    );
            }
            return Empty.ApplyAll(ops);
        }

        /// <summary>
        /// Compares every field by content; NextPieceId counts too, so a board that undid a summon differs from the board before it.
        /// </summary>
        public bool Equals(BoardState other) =>
            other != null
            && NextPieceId == other.NextPieceId
            && ImmutableContentEquality.AreEqual(Squares, other.Squares)
            && ImmutableContentEquality.AreEqual(OnBoard, other.OnBoard, Equals)
            && ImmutableContentEquality.AreEqual(Captured, other.Captured, Equals);

        public override int GetHashCode() =>
            HashCode.Combine(OnBoard.Count, Captured.Count, NextPieceId);

        public override string ToString() => BoardStateDumper.Dump(this);
    }
}
