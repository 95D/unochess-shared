namespace UnoChessShared.ParkDomain.Event
{
    /// <summary>
    /// A park event announcing a player's new character.
    /// </summary>
    public sealed record PlayerCharacterChangedEvent(string PlayerId, string CharacterId)
        : ParkEvent(PlayerId)
    {
        public override string ToString() => $"PlayerCharacterChanged {PlayerId} -> {CharacterId}";
    }
}
