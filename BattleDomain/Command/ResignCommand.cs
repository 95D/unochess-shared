namespace UnoChessShared.BattleDomain.Command
{
    /// <summary>
    /// A player command that concedes the game to the opponent.
    /// </summary>
    public sealed record ResignCommand : BattleCommand;
}
