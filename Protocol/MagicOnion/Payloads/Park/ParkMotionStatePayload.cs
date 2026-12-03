using MessagePack;

namespace UnoChessShared.Protocol.Payloads.Park
{
    /// <summary>
    /// A wire payload of a player's confirmed motion; times are server UTC ticks.
    /// </summary>
    [MessagePackObject]
    public sealed class ParkMotionStatePayload
    {
        [Key(0)]
        public float OriginX { get; set; }

        [Key(1)]
        public float OriginZ { get; set; }

        [Key(2)]
        public long StartedAt { get; set; }

        /// <summary>
        /// A direction index.
        /// </summary>
        [Key(3)]
        public byte Heading { get; set; }

        [Key(4)]
        public bool IsMoving { get; set; }

        [Key(5)]
        public bool IsRunning { get; set; }

        /// <summary>
        /// wire id: ParkDiscreteActionKindIndexTable
        /// </summary>
        [Key(6)]
        public byte DiscreteAction { get; set; }

        /// <summary>
        /// A direction index.
        /// </summary>
        [Key(7)]
        public byte DiscreteActionDirection { get; set; }

        [Key(8)]
        public long DashReadyAt { get; set; }

        [Key(9)]
        public long JumpReadyAt { get; set; }
    }
}
