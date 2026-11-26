namespace UnoChessShared.BattleDomain.Command
{
    /// <summary>
    /// A player command that moves a piece; a pawn reaching its promotion rank then awaits a <see cref="PromoteCommand"/>.
    /// </summary>
    public sealed record MoveCommand(int PieceId, int To) : BattleCommand;
}
