using UnoChessShared.BattleDomain.BoardSquare;
using UnoChessShared.BattleDomain.Enums;

namespace UnoChessShared.BattleDomain.Model
{
    /// <summary>
    /// A piece's state at one side of a board op, including the channel it lives in; the op carries the piece's id.
    /// </summary>
    /// <param name="Square">Square index on the board, or <see cref="SquareIndex.None"/> off it.</param>
    public sealed record PieceTransitionState(
        PieceType Type,
        PlayerColor Owner,
        int Square,
        bool HasMoved,
        PieceChannel Channel
    )
    {
        internal static PieceTransitionState Of(PieceSnapshot piece, PieceChannel channel) =>
            new PieceTransitionState(
                piece.Type,
                piece.Owner,
                piece.Square,
                piece.HasMoved,
                channel
            );

        internal PieceSnapshot ToSnapshot(int id) =>
            new PieceSnapshot(id, Type, Owner, Square, HasMoved);

        public override string ToString() =>
            $"{Owner} {Type} @{SquareIndex.ToAlgebraic(Square)} ({Channel})";
    }
}
