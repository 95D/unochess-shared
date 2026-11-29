using MessagePack;

namespace UnoChessShared.Protocol.Payloads.Account
{
    /// <summary>
    /// An authenticated session: a short-lived access token and a rotating refresh token that renews it.
    /// </summary>
    [MessagePackObject]
    public sealed class AuthSessionPayload
    {
        [Key(0)]
        public PlayerProfilePayload Profile { get; set; }

        /// <summary>
        /// Bearer token for the Authorization header of authenticated calls and hub connections.
        /// </summary>
        [Key(1)]
        public string AccessToken { get; set; }

        [Key(2)]
        public long AccessTokenExpiresAt { get; set; }

        /// <summary>
        /// Replaced on every refresh; the client keeps only the newest one.
        /// </summary>
        [Key(3)]
        public string RefreshToken { get; set; }

        [Key(4)]
        public long RefreshTokenExpiresAt { get; set; }
    }
}
