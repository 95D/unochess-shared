using System;
using UnoChessShared.BattleDomain.BoardSquare;
using UnoChessShared.BattleDomain.Enums;

namespace UnoChessShared.BattleDomain.Model
{
    /// <summary>
    /// A pure checker that a board op fits the board it is applied to and leaves the board whole, throwing otherwise.
    /// It guards the board's own invariants; whether an action is legal is decided earlier, by command validation.
    /// </summary>
    internal static class BoardOpGuard
    {
        /// <summary>
        /// Checks that the piece is exactly in the op's Before state; a Before in no channel means the piece is not in the board state.
        /// </summary>
        /// <param name="current">The piece's state in the board now, or null when it is in no channel.</param>
        public static void RequireCurrent(BoardOp op, PieceTransitionState current)
        {
            var isAsRecorded =
                op.Before.Channel == PieceChannel.None
                    ? current == null
                    : op.Before.Equals(current);
            if (!isAsRecorded)
                throw Inconsistent(
                    op,
                    $"the piece is {current?.ToString() ?? "not in the board state"}"
                );
        }

        /// <summary>
        /// Checks that the op's piece id is not below PieceIds.First and that the board can hold the op's After state.
        /// </summary>
        /// <param name="occupant">The piece now on After's square, or null.</param>
        public static void RequirePlaceable(BoardOp op, PieceSnapshot occupant)
        {
            if (op.PieceId < PieceIds.First)
                throw Inconsistent(op, $"piece ids start at {PieceIds.First}");
            var after = op.After;
            switch (after.Channel)
            {
                case PieceChannel.Board:
                    RequireTypeAndOwner(op);
                    var isFree =
                        SquareIndex.IsValid(after.Square)
                        && (occupant == null || occupant.Id == op.PieceId);
                    if (!isFree)
                        throw Inconsistent(op, "the square is off the board or occupied");
                    break;
                case PieceChannel.Captured:
                case PieceChannel.None:
                    if (after.Square != SquareIndex.None)
                        throw Inconsistent(op, "a piece off the board is on no square");
                    break;
                default:
                    throw Inconsistent(op, $"{after.Channel} is not a channel");
            }
        }

        /// <summary>
        /// Checks that a swap stays on the board and that its other piece is on After's square.
        /// </summary>
        /// <param name="other">The piece now on After's square, or null.</param>
        public static void RequireSwappable(BoardOp op, PieceSnapshot other)
        {
            var isOnBoard =
                op.Before.Channel == PieceChannel.Board && op.After.Channel == PieceChannel.Board;
            if (!isOnBoard)
                throw Inconsistent(op, "a swap stays on the board");
            if (op.OtherPieceId == op.PieceId)
                throw Inconsistent(op, "a piece cannot swap with itself");
            RequireTypeAndOwner(op);
            if (other == null || other.Id != op.OtherPieceId)
                throw Inconsistent(
                    op,
                    $"#{op.OtherPieceId} is not at {SquareIndex.ToAlgebraic(op.After.Square)}"
                );
        }

        /// <summary>
        /// Throws when the op's After state, about to be on the board, has no defined type or owner.
        /// </summary>
        private static void RequireTypeAndOwner(BoardOp op)
        {
            var hasTypeAndOwner =
                op.After.Type != PieceType.None
                && op.After.Owner != PlayerColor.None
                && Enum.IsDefined(typeof(PieceType), op.After.Type)
                && Enum.IsDefined(typeof(PlayerColor), op.After.Owner);
            if (!hasTypeAndOwner)
                throw Inconsistent(op, "a piece needs a type and an owner");
        }

        /// <summary>
        /// The error for an op that does not fit the board, in one message format for every check.
        /// </summary>
        public static InvalidOperationException Inconsistent(BoardOp op, string reason) =>
            new InvalidOperationException($"Cannot apply [{op}]: {reason}.");
    }
}
