namespace UnoChessShared.BattleDomain.Event
{
    /// <summary>
    /// An immutable base battle event with a match-wide, monotonically increasing Seq.
    /// </summary>
    public abstract record GameEvent(long Seq, int TurnId);
}
