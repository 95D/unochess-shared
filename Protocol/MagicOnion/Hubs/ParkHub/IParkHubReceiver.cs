using UnoChessShared.Protocol.Payloads.Park;

namespace UnoChessShared.Protocol.Hubs.ParkHub
{
    /// <summary>
    /// A client-side receiver of the park updates the server pushes.
    /// </summary>
    public interface IParkHubReceiver
    {
        /// <summary>
        /// Another player entering the park, or entering again after a reconnect; never sent for the caller itself.
        /// </summary>
        void OnPlayerJoined(ParkPlayerPayload player);

        /// <summary>
        /// A player leaving the park, by its own call or a lost connection.
        /// </summary>
        void OnPlayerLeft(string playerId);

        /// <summary>
        /// Another player's confirmed motion, or the caller's own when the server moved its command's time or rejected it.
        /// </summary>
        void OnPlayerMotionChanged(string playerId, ParkMotionStatePayload motion);

        /// <summary>
        /// A friendly match invite to the caller, answered with <see cref="IParkHub.RespondInviteAsync"/>.
        /// </summary>
        void OnInvited(string fromPlayerId, string fromNickname);

        /// <summary>
        /// The invited player declined the caller's invite.
        /// </summary>
        void OnInviteDeclined(string byPlayerId);

        /// <summary>
        /// An invite to the caller that can no longer be answered: its sender took it back or left the park.
        /// </summary>
        void OnInviteCanceled(string fromPlayerId);

        /// <summary>
        /// A match the caller takes part in, joined with <see cref="BattleHub.IBattleHub.JoinAsync"/>.
        /// </summary>
        void OnMatchFound(MatchInfoPayload match);

        /// <summary>
        /// A player in the park changed its avatar character.
        /// </summary>
        void OnPlayerCharacterChanged(string playerId, string characterId);
    }
}
