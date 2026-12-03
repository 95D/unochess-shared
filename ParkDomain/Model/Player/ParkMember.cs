using UnoChessShared.ParkDomain.Model.Motion;

namespace UnoChessShared.ParkDomain.Model.Player
{
    /// <summary>
    /// An immutable snapshot of one player in the park.
    /// </summary>
    public sealed record ParkMember(
        string PlayerId,
        string Nickname,
        string CharacterId,
        ParkMotionState Motion
    )
    {
        public override string ToString() => $"{PlayerId} ({Nickname}, {CharacterId}) {Motion}";
    }
}
