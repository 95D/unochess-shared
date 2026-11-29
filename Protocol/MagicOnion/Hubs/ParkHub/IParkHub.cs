using System.Threading.Tasks;
using MagicOnion;
using UnoChessShared.Protocol.Payloads.Battle.Model;
using UnoChessShared.Protocol.Payloads.Common;
using UnoChessShared.Protocol.Payloads.Park;

namespace UnoChessShared.Protocol.Hubs.ParkHub
{
    /// <summary>
    /// A streaming hub for park position sync, friendly match invites and quick match,
    /// identifying the caller by the connection's auth token.
    /// </summary>
    public interface IParkHub : IStreamingHub<IParkHub, IParkHubReceiver>
    {
        /// <summary>
        /// Joins the park as the authenticated player, using the nickname and character stored on the server.
        /// </summary>
        /// <returns>Players already in the park</returns>
        Task<ParkPlayerPayload[]> JoinAsync();
        Task LeaveAsync();
        Task MoveAsync(float x, float z);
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
        /// The caller's in-progress match, or null if none.
        /// For recovering a missed <see cref="IParkHubReceiver.OnMatchFound"/> push (e.g. while in the background); call right after reconnecting.
        /// </summary>
        Task<MatchInfoPayload> GetActiveMatchAsync();

        /// <summary>
        /// Changes the caller's avatar character. Saved on the server so it persists across sessions, and broadcast to other players in the park.
        /// </summary>
        Task<CommandResultPayload> SetCharacterAsync(string characterId);
    }
}
