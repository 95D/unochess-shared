namespace UnoChessShared.ParkDomain.Event
{
    /// <summary>
    /// A park event announcing a player who left.
    /// </summary>
    public sealed record PlayerLeftEvent(string PlayerId) : ParkEvent(PlayerId)
    {
        public override string ToString() => $"PlayerLeft {PlayerId}";
    }
}
