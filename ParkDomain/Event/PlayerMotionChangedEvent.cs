using UnoChessShared.ParkDomain.Model.Motion;

namespace UnoChessShared.ParkDomain.Event
{
    /// <summary>
    /// A park event announcing a player's confirmed motion.
    /// </summary>
    /// <param name="IsTimeAdjusted">The command's time was moved into the trusted window, so the sender's prediction differs from the confirmed motion.</param>
    public sealed record PlayerMotionChangedEvent(
        string PlayerId,
        ParkMotionState Motion,
        bool IsTimeAdjusted
    ) : ParkEvent(PlayerId)
    {
        public override string ToString() =>
            $"PlayerMotionChanged {PlayerId} {Motion}{(IsTimeAdjusted ? " (time adjusted)" : "")}";
    }
}
