using MessagePack;

namespace UnoChessShared.Protocol.Payloads.Account
{
    /// <summary>
    /// A player's public profile; playerId is an identifier, not a credential.
    /// </summary>
    [MessagePackObject]
    public sealed class PlayerProfilePayload
    {
        [Key(0)]
        public string PlayerId { get; set; }

        [Key(1)]
        public string Nickname { get; set; }

        /// <summary>
        /// ID of the last chosen park avatar character (an id from the client's CharacterCatalog). Empty = default character.
        /// </summary>
        [Key(2)]
        public string CharacterId { get; set; }
    }
}
