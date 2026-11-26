using UnoChessShared.BattleDomain.Enums;

namespace UnoChessShared.BattleDomain.Event
{
    /// <summary>
    /// A battle event announcing that a turn ended and why.
    /// </summary>
    public sealed record TurnEndedEvent(
        long Seq,
        int TurnId,
        PlayerColor Player,
        TurnEndReason Reason
    ) : GameEvent(Seq, TurnId)
    {
        public override string ToString() => $"[{Seq}] T{TurnId} TurnEnded {Player} ({Reason})";
    }
}
