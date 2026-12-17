using System.Threading.Tasks;
using MagicOnion;
using UnoChessShared.Protocol.Payloads.Battle.Model;
using UnoChessShared.Protocol.Payloads.Common;
using UnoChessShared.Protocol.Payloads.Park;

namespace UnoChessShared.Protocol.Hubs.ParkHub
{
    /// <summary>
    /// A streaming hub for park motion sync, friendly match invites and quick match,
    /// identifying the caller by the connection's auth token.
    /// </summary>
    public interface IParkHub : IStreamingHub<IParkHub, IParkHubReceiver>
    {
        /// <summary>
        /// Joins the park as the authenticated player, with its stored nickname and character;
        /// fails with ParkFull when the park is full. Calling it again after a reconnect resyncs the whole park.
        /// </summary>
        Task<ParkJoinResultPayload> JoinAsync();
        Task LeaveAsync();

        /// <summary>
        /// Sends the caller's motion command only when its motion changes.
        /// When the server moves the command's time or rejects it, the caller receives its own confirmed motion
        /// through <see cref="IParkHubReceiver.OnPlayerMotionChanged"/>.
        /// </summary>
        Task MotionAsync(ParkMotionCommandPayload command);

        /// <summary>
        /// The server time, for estimating the clock offset. Called periodically, it is also the heartbeat:
        /// a connection whose call or reply stops arriving in time counts as gone.
        /// </summary>
        Task<ClockSyncPayload> SyncClockAsync(long clientSentAt);
        Task<CommandResultPayload> QuickMatchAsync();
        Task CancelQuickMatchAsync();

        /// <summary>
        /// Invites a player to a friendly match. customRules may be null to play the base rules;
        /// invalid overrides fail with InvalidCustomRules.
        /// </summary>
        Task<CommandResultPayload> InviteAsync(
            string targetPlayerId,
            CustomRulesPayload customRules
        );
        Task<CommandResultPayload> RespondInviteAsync(string fromPlayerId, bool accept);

        /// <summary>
        /// Takes back the caller's invite to a player; does nothing if there is none.
        /// </summary>
        Task CancelInviteAsync(string targetPlayerId);

        /// <summary>
        /// The caller's in-progress match, or null if none,
        /// for recovering a missed <see cref="IParkHubReceiver.OnMatchFound"/> after a reconnect.
        /// </summary>
        Task<MatchInfoPayload> GetActiveMatchAsync();

        /// <summary>
        /// Changes the caller's avatar character, kept across sessions.
        /// </summary>
        Task<CommandResultPayload> SetCharacterAsync(string characterId);
    }
}
