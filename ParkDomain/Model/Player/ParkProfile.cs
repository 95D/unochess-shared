namespace UnoChessShared.ParkDomain.Model.Player
{
    /// <summary>
    /// A player about to enter the park, as the server stores it.
    /// </summary>
    public sealed record ParkProfile(string PlayerId, string Nickname, string CharacterId);
}
