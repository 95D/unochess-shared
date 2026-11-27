using MessagePack;

namespace UnoChessShared.Protocol.Payloads.Account
{
    /// <summary>
    /// An authenticated session.
    /// </summary>
    [MessagePackObject]
    public sealed class AuthSessionPayload
    {
        [Key(0)]
        public PlayerProfilePayload Profile { get; set; }

        /// <summary>
        /// Bearer token sent as the Authorization header of every service call and hub connection.
        /// </summary>
        [Key(1)]
        public string AccessToken { get; set; }

        /// <summary>
        /// Expiry of <see cref="AccessToken"/> in Unix seconds (UTC). Log in again with the guest secret before it passes.
        /// </summary>
        [Key(2)]
        public long AccessTokenExpiresAt { get; set; }
    }
}
