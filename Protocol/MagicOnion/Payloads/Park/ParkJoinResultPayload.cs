using MessagePack;
using UnoChessShared.Protocol.Codes;

namespace UnoChessShared.Protocol.Payloads.Park
{
    /// <summary>
    /// A park join result carrying every player and the server time on success, or the error code on failure.
    /// </summary>
    [MessagePackObject]
    public sealed class ParkJoinResultPayload
    {
        [Key(0)]
        public bool IsSuccess { get; set; }

        /// <inheritdoc cref="Common.CommandResultPayload.DebugMessage"/>
        [Key(1)]
        public string DebugMessage { get; set; }

        [Key(2)]
        public ErrorCode ErrorCode { get; set; }

        /// <summary>
        /// Every player in the park, the caller included.
        /// </summary>
        [Key(3)]
        public ParkPlayerPayload[] Players { get; set; }

        /// <summary>
        /// Server UTC ticks when the join was handled; a first clock estimate before any clock sync.
        /// </summary>
        [Key(4)]
        public long ServerNow { get; set; }
    }
}
