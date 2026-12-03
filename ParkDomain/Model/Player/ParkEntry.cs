namespace UnoChessShared.ParkDomain.Model.Player
{
    /// <summary>
    /// A handle of one stay in the park, required by every later call of that stay.
    /// It stops working once the player leaves or enters again; the engine issues a new id on every entry,
    /// so a replaced handle never equals the current one.
    /// </summary>
    public sealed record ParkEntry
    {
        internal ParkEntry(string playerId, long id)
        {
            PlayerId = playerId;
            Id = id;
        }

        public string PlayerId { get; }

        internal long Id { get; }

        public override string ToString() => $"{PlayerId}#{Id}";
    }
}
