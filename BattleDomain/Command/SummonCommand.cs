using UnoChessShared.BattleDomain.Enums;

namespace UnoChessShared.BattleDomain.Command
{
    /// <summary>
    /// A player command that places a new piece in the player's home zone.
    /// </summary>
    public sealed record SummonCommand(PieceType Type, int Square) : BattleCommand;
}
