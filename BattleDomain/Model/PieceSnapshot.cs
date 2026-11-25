using UnoChessShared.BattleDomain.BoardSquare;
using UnoChessShared.BattleDomain.Enums;

namespace UnoChessShared.BattleDomain.Model
{
    /// <summary>
    /// An immutable snapshot of one piece, on the board or captured (then Square is None).
    /// </summary>
    /// <param name="Square">Square index (see <see cref="SquareIndex"/>).</param>
    public sealed record PieceSnapshot(
        int Id,
        PieceType Type,
        PlayerColor Owner,
        int Square,
        bool HasMoved
    )
    {
        public override string ToString() =>
            $"#{Id} {Owner} {Type} @{SquareIndex.ToAlgebraic(Square)}";
    }
}
