using UnoChessShared.ParkDomain.Model.Motion;

namespace UnoChessShared.ParkDomain.Model.Player
{
    /// <summary>
    /// A player's current stay in the park; the engine replaces it on every change.
    /// </summary>
    internal sealed record MemberState(
        ParkEntry Entry,
        string Nickname,
        string CharacterId,
        ParkMotionState Motion,
        MemberCommandQuota Quota
    )
    {
        public ParkMember ToMember() =>
            new ParkMember(Entry.PlayerId, Nickname, CharacterId, Motion);
    }
}
