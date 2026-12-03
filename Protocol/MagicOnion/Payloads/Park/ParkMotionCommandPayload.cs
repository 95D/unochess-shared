using MessagePack;

namespace UnoChessShared.Protocol.Payloads.Park
{
    /// <summary>
    /// A wire payload of a motion command; IssuedAt is the client's estimate of server UTC ticks.
    /// </summary>
    [MessagePackObject]
    public sealed class ParkMotionCommandPayload
    {
        /// <summary>
        /// wire id: ParkMotionCommandKindIndexTable
        /// </summary>
        [Key(0)]
        public byte Kind { get; set; }

        /// <summary>
        /// A direction index.
        /// </summary>
        [Key(1)]
        public byte Direction { get; set; }

        [Key(2)]
        public bool IsRunning { get; set; }

        [Key(3)]
        public long IssuedAt { get; set; }
    }
}
