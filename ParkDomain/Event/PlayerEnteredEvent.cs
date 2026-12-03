using UnoChessShared.ParkDomain.Model.Player;

namespace UnoChessShared.ParkDomain.Event
{
    /// <summary>
    /// A park event announcing a player who entered; a re-entry announces the player again.
    /// </summary>
    public sealed record PlayerEnteredEvent(ParkMember Member) : ParkEvent(Member.PlayerId)
    {
        public override string ToString() => $"PlayerEntered {Member}";
    }
}
