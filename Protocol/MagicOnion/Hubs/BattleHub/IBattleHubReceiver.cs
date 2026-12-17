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
        /// <param name="decisionEndsAt">
        /// Server UTC ticks when the decision pending after these events times out, 0 if none is pending.
        /// </param>
        void OnBattleEvents(GameEventPayload[] events, long decisionEndsAt);
    }
}
