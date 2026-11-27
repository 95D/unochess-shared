using MessagePack;
using UnoChessShared.Protocol.Codes;

namespace UnoChessShared.Protocol.Payloads.Account
{
    /// <summary>
    /// A guest account creation result.
    /// </summary>
    [MessagePackObject]
    public sealed class GuestAccountPayload
    {
        [Key(0)]
        public bool IsSuccess { get; set; }

        /// <inheritdoc cref="Common.CommandResultPayload.DebugMessage"/>
        [Key(1)]
        public string DebugMessage { get; set; }

        [Key(2)]
        public ErrorCode ErrorCode { get; set; }

        /// <summary>
        /// Server-generated random credential. Returned only here; the client stores it in secure storage
        /// and sends it only to LoginGuestAsync. The server keeps only its hash.
        /// </summary>
        [Key(3)]
        public string GuestSecret { get; set; }

        /// <summary>
        /// The account's first session; set only on success.
        /// </summary>
        [Key(4)]
        public AuthSessionPayload Session { get; set; }
    }
}
