namespace UnoChessShared.ParkDomain.Event
{
    /// <summary>
    /// An immutable base park event about one player.
    /// </summary>
    public abstract record ParkEvent(string PlayerId);
}
