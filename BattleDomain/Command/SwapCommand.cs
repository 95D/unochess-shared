namespace UnoChessShared.BattleDomain.Command
{
    /// <summary>
    /// A player command that swaps the squares and owners of one own piece and one opponent piece.
    /// </summary>
    public sealed record SwapCommand(int MyPieceId, int TheirPieceId) : BattleCommand;
}
