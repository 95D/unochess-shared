using MessagePack;
using UnoChessShared.Protocol.Codes;

namespace UnoChessShared.Protocol.Payloads.Account
{
    /// <summary>
    /// A guest ID token issue result.
    /// </summary>
    [MessagePackObject]
    public sealed class GuestIdTokenResultPayload
    {
        [Key(0)]
        public bool IsSuccess { get; set; }

        /// <inheritdoc cref="Common.CommandResultPayload.DebugMessage"/>
        [Key(1)]
        public string DebugMessage { get; set; }

        [Key(2)]
        public ErrorCode ErrorCode { get; set; }

        /// <summary>
        /// Server-signed. Until another provider is linked it is the guest's only means of recovery
        /// once the refresh token is lost, so the client keeps it in secure storage.
        /// </summary>
        [Key(3)]
        public string IdToken { get; set; }
    }
}
