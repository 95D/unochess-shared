using System;
using UnoChessShared.ParkDomain.Model.Motion;
using UnoChessShared.ParkDomain.Model.Space;
using UnoChessShared.Protocol.Mapping.IndexTables;
using UnoChessShared.Protocol.Payloads.Park;

namespace UnoChessShared.Protocol.Mapping
{
    /// <summary>
    /// A pure mapper between <see cref="ParkMotionState"/> and <see cref="ParkMotionStatePayload"/>; times travel as UTC ticks.
    /// An unknown discrete action or an out-of-range direction from the wire throws.
    /// </summary>
    public static class ParkMotionStatePayloadMapper
    {
        public static ParkMotionStatePayload ToWire(ParkMotionState motion)
        {
            if (motion == null)
                throw new ArgumentNullException(nameof(motion));
            return new ParkMotionStatePayload
            {
                OriginX = motion.Origin.X,
                OriginZ = motion.Origin.Z,
                StartedAt = motion.StartedAt.UtcTicks,
                Heading = (byte)motion.Heading.Index,
                IsMoving = motion.IsMoving,
                IsRunning = motion.IsRunning,
                DiscreteAction = ParkDiscreteActionKindIndexTable.ToWire(motion.DiscreteAction),
                DiscreteActionDirection = (byte)motion.DiscreteActionDirection.Index,
                DashReadyAt = motion.DashReadyAt.UtcTicks,
                JumpReadyAt = motion.JumpReadyAt.UtcTicks,
            };
        }

        public static ParkMotionState ToDomain(ParkMotionStatePayload motion)
        {
            if (motion == null)
                throw new ArgumentNullException(nameof(motion));
            return new ParkMotionState(
                new ParkPosition(motion.OriginX, motion.OriginZ),
                new DateTimeOffset(motion.StartedAt, TimeSpan.Zero),
                new ParkDirection(motion.Heading),
                motion.IsMoving,
                motion.IsRunning,
                ParkDiscreteActionKindIndexTable.ToDomain(motion.DiscreteAction),
                new ParkDirection(motion.DiscreteActionDirection),
                new DateTimeOffset(motion.DashReadyAt, TimeSpan.Zero),
                new DateTimeOffset(motion.JumpReadyAt, TimeSpan.Zero)
            );
        }
    }
}
