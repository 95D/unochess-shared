using UnoChessShared.BattleDomain.BoardSquare;
using UnoChessShared.BattleDomain.Enums;

namespace UnoChessShared.BattleDomain.Model
{
    /// <summary>
    /// An immutable, exactly invertible atomic change of one piece from its Before state to its After state.
    /// </summary>
    /// <param name="OtherPieceId">The other piece of a Swap, which moves from After's square to Before's; otherwise <see cref="PieceIds.None"/>.</param>
    public sealed record BoardOp(
        BoardOpType Type,
        int PieceId,
        PieceTransitionState Before,
        PieceTransitionState After,
        int OtherPieceId = PieceIds.None
    )
    {
        public override string ToString() =>
            Type switch
            {
                BoardOpType.Move =>
                    $"Move #{PieceId} {SquareIndex.ToAlgebraic(Before.Square)}->{SquareIndex.ToAlgebraic(After.Square)}",
                BoardOpType.Remove => $"Remove #{PieceId} {Before} -> {After.Channel}",
                BoardOpType.Restore => $"Restore #{PieceId} {After} <- {Before.Channel}",
                BoardOpType.ChangeType => $"ChangeType #{PieceId} {Before.Type}->{After.Type}",
                BoardOpType.ChangeOwner => $"ChangeOwner #{PieceId} {Before.Owner}->{After.Owner}",
                BoardOpType.Swap =>
                    $"Swap #{PieceId}@{SquareIndex.ToAlgebraic(Before.Square)} <-> #{OtherPieceId}@{SquareIndex.ToAlgebraic(After.Square)}",
                _ => Type.ToString(),
            };
    }
}
