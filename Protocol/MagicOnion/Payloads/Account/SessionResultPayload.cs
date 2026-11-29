using MessagePack;
using UnoChessShared.Protocol.Codes;

namespace UnoChessShared.Protocol.Payloads.Account
{
    /// <summary>
    /// A session start or renewal result.
    /// </summary>
    [MessagePackObject]
    public sealed class SessionResultPayload
    {
        [Key(0)]
        public bool IsSuccess { get; set; }

        /// <inheritdoc cref="Common.CommandResultPayload.DebugMessage"/>
        [Key(1)]
        public string DebugMessage { get; set; }

        [Key(2)]
        public ErrorCode ErrorCode { get; set; }

        [Key(3)]
        public AuthSessionPayload Session { get; set; }
    }
}
