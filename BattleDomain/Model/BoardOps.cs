using UnoChessShared.BattleDomain.BoardSquare;
using UnoChessShared.BattleDomain.Enums;

namespace UnoChessShared.BattleDomain.Model
{
    /// <summary>
    /// A factory that creates board ops and computes their exact inverses.
    /// </summary>
    internal static class BoardOps
    {
        /// <summary>
        /// Moves a piece on the board to another square and marks it moved.
        /// </summary>
        public static BoardOp Move(PieceSnapshot piece, int to)
        {
            var before = PieceTransitionState.Of(piece, PieceChannel.Board);
            return new BoardOp(
                BoardOpType.Move,
                piece.Id,
                before,
                before with
                {
                    Square = to,
                    HasMoved = true,
                }
            );
        }

        /// <summary>
        /// Captures a piece: it leaves the board for the captured pieces, keeping its state for the inverse.
        /// </summary>
        public static BoardOp Remove(PieceSnapshot piece)
        {
            var before = PieceTransitionState.Of(piece, PieceChannel.Board);
            return new BoardOp(
                BoardOpType.Remove,
                piece.Id,
                before,
                before with
                {
                    Square = SquareIndex.None,
                    Channel = PieceChannel.Captured,
                }
            );
        }

        /// <summary>
        /// Brings a piece into the board state on its square, as the initial setup does.
        /// </summary>
        public static BoardOp Restore(PieceSnapshot piece)
        {
            var after = PieceTransitionState.Of(piece, PieceChannel.Board);
            return new BoardOp(
                BoardOpType.Restore,
                piece.Id,
                after with
                {
                    Square = SquareIndex.None,
                    Channel = PieceChannel.None,
                },
                after
            );
        }

        /// <summary>
        /// Brings a new piece onto the board already marked as moved, so it can neither castle nor make a pawn double step.
        /// </summary>
        public static BoardOp Summon(int pieceId, PieceType type, PlayerColor owner, int square) =>
            Restore(new PieceSnapshot(pieceId, type, owner, square, true));

        /// <summary>
        /// Changes a piece's type (promotion).
        /// </summary>
        public static BoardOp ChangeType(PieceSnapshot piece, PieceType to)
        {
            var before = PieceTransitionState.Of(piece, PieceChannel.Board);
            return new BoardOp(BoardOpType.ChangeType, piece.Id, before, before with { Type = to });
        }

        /// <summary>
        /// Changes a piece's owner.
        /// </summary>
        public static BoardOp ChangeOwner(PieceSnapshot piece, PlayerColor to)
        {
            var before = PieceTransitionState.Of(piece, PieceChannel.Board);
            return new BoardOp(
                BoardOpType.ChangeOwner,
                piece.Id,
                before,
                before with
                {
                    Owner = to,
                }
            );
        }

        /// <summary>
        /// Exchanges the squares of two pieces on the board.
        /// </summary>
        public static BoardOp Swap(PieceSnapshot piece, PieceSnapshot other)
        {
            var before = PieceTransitionState.Of(piece, PieceChannel.Board);
            return new BoardOp(
                BoardOpType.Swap,
                piece.Id,
                before,
                before with
                {
                    Square = other.Square,
                },
                other.Id
            );
        }

        /// <summary>
        /// Returns the op that undoes op exactly when applied right after it: the same change from After back to Before.
        /// </summary>
        public static BoardOp Inverse(BoardOp op) =>
            new BoardOp(InverseType(op.Type), op.PieceId, op.After, op.Before, op.OtherPieceId);

        private static BoardOpType InverseType(BoardOpType type) =>
            type switch
            {
                BoardOpType.Remove => BoardOpType.Restore,
                BoardOpType.Restore => BoardOpType.Remove,
                _ => type,
            };
    }
}
