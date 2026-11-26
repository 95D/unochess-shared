using UnoChessShared.BattleDomain.Enums;

namespace UnoChessShared.BattleDomain.Event
{
    /// <summary>
    /// A battle event announcing the start of a player's turn.
    /// </summary>
    public sealed record TurnStartedEvent(long Seq, int TurnId, PlayerColor Player)
        : GameEvent(Seq, TurnId)
    {
        public override string ToString() => $"[{Seq}] T{TurnId} TurnStarted {Player}";
    }
}
