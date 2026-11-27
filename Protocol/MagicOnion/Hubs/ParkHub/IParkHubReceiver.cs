using UnoChessShared.Protocol.Payloads.Park;

namespace UnoChessShared.Protocol.Hubs.ParkHub
{
    /// <summary>
    /// A client-side receiver of the park updates the server pushes.
    /// </summary>
    public interface IParkHubReceiver
    {
        void OnPlayerJoined(ParkPlayerPayload player);
        void OnPlayerLeft(string playerId);
        void OnPlayerMoved(string playerId, float x, float z);
        void OnInvited(string fromPlayerId, string fromNickname);
        void OnInviteDeclined(string byPlayerId);
        void OnMatchFound(MatchInfoPayload match);
        void OnPlayerCharacterChanged(string playerId, string characterId);
    }
}
