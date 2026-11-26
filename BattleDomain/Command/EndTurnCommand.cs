namespace UnoChessShared.BattleDomain.Command
{
    /// <summary>
    /// A player command that ends the current turn voluntarily.
    /// </summary>
    public sealed record EndTurnCommand : BattleCommand;
}
