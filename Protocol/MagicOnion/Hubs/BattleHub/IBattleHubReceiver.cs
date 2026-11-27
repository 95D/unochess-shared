using UnoChessShared.Protocol.Payloads.Battle.Event;

namespace UnoChessShared.Protocol.Hubs.BattleHub
{
    /// <summary>
    /// A client-side receiver of the battle events the server pushes.
    /// </summary>
    public interface IBattleHubReceiver
    {
        /// <summary>
        /// Receives the events the server judged; the events of one command arrive as one batch.
        /// </summary>
        void OnBattleEvents(GameEventPayload[] events);
    }
}
