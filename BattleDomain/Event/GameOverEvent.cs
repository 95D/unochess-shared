using UnoChessShared.BattleDomain.Enums;

namespace UnoChessShared.BattleDomain.Event
{
    /// <summary>
    /// A battle event announcing the winner (None for a draw) and why the game ended.
    /// </summary>
    public sealed record GameOverEvent(
        long Seq,
        int TurnId,
        PlayerColor Winner,
        GameOverReason Reason
    ) : GameEvent(Seq, TurnId)
    {
        public override string ToString() => $"[{Seq}] T{TurnId} GameOver {Winner} ({Reason})";
    }
}
