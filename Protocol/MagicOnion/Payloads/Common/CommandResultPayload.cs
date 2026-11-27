using MessagePack;
using UnoChessShared.Protocol.Codes;

namespace UnoChessShared.Protocol.Payloads.Common
{
    /// <summary>
    /// A common command result of hub and service calls.
    /// </summary>
    [MessagePackObject]
    public sealed class CommandResultPayload
    {
        [Key(0)]
        public bool IsSuccess { get; set; }

        /// <summary>
        /// Developer-facing diagnostic text; never shown to players.
        /// </summary>
        [Key(1)]
        public string DebugMessage { get; set; }

        /// <summary>
        /// The failure's cause, which drives client handling.
        /// </summary>
        [Key(2)]
        public ErrorCode ErrorCode { get; set; }

        public static CommandResultPayload Success() =>
            new CommandResultPayload { IsSuccess = true };

        public static CommandResultPayload Fail(ErrorCode errorCode, string debugMessage = null) =>
            new CommandResultPayload
            {
                IsSuccess = false,
                ErrorCode = errorCode,
                DebugMessage = debugMessage,
            };
    }
}
