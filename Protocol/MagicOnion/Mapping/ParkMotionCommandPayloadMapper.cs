using System;
using UnoChessShared.ParkDomain.Model.Motion;
using UnoChessShared.ParkDomain.Model.Space;
using UnoChessShared.Protocol.Mapping.IndexTables;
using UnoChessShared.Protocol.Payloads.Park;

namespace UnoChessShared.Protocol.Mapping
{
    /// <summary>
    /// A pure mapper between <see cref="ParkMotionCommand"/> and <see cref="ParkMotionCommandPayload"/>; times travel as UTC ticks.
    /// An unknown kind or an out-of-range direction from the wire throws.
    /// </summary>
    public static class ParkMotionCommandPayloadMapper
    {
        public static ParkMotionCommandPayload ToWire(ParkMotionCommand command)
        {
            if (command == null)
                throw new ArgumentNullException(nameof(command));
            return new ParkMotionCommandPayload
            {
                Kind = ParkMotionCommandKindIndexTable.ToWire(command.Kind),
                Direction = (byte)command.Direction.Index,
                IsRunning = command.IsRunning,
                IssuedAt = command.IssuedAt.UtcTicks,
            };
        }

        public static ParkMotionCommand ToDomain(ParkMotionCommandPayload command)
        {
            if (command == null)
                throw new ArgumentNullException(nameof(command));
            return new ParkMotionCommand(
                ParkMotionCommandKindIndexTable.ToDomain(command.Kind),
                new ParkDirection(command.Direction),
                command.IsRunning,
                new DateTimeOffset(command.IssuedAt, TimeSpan.Zero)
            );
        }
    }
}
