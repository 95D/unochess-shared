using MessagePack;
using UnoChessShared.Protocol.Codes;
using UnoChessShared.Protocol.Payloads.Battle.Event;

namespace UnoChessShared.Protocol.Payloads.Battle
{
    /// <summary>
    /// A battle join result carrying my color and the event log on success, or the error code on failure.
    /// </summary>
    [MessagePackObject]
    public sealed class JoinBattleResultPayload
    {
        [Key(0)]
        public bool IsSuccess { get; set; }

        /// <inheritdoc cref="Common.CommandResultPayload.DebugMessage"/>
        [Key(1)]
        public string DebugMessage { get; set; }

        [Key(2)]
        public ErrorCode ErrorCode { get; set; }

        /// <summary>
        /// wire id: PlayerColorIndexTable
        /// </summary>
        [Key(3)]
        public byte MyColor { get; set; }

        /// <summary>
        /// The full event log up to the moment of joining (used the same way on reconnect).
        /// </summary>
        [Key(4)]
        public GameEventPayload[] Events { get; set; }

        /// <summary>
        /// Server UTC ticks when the decision pending after <see cref="Events"/> times out, 0 if none is pending.
        /// </summary>
        [Key(5)]
        public long DecisionEndsAt { get; set; }

        /// <summary>
        /// Server UTC ticks when the join was handled, for estimating the server clock.
        /// </summary>
        [Key(6)]
        public long ServerNow { get; set; }
    }
}
