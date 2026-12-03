using System;
using System.IO;
using UnoChessShared.ParkDomain.Enums;

namespace UnoChessShared.Protocol.Mapping.IndexTables
{
    /// <summary>
    /// A wire id table mapping <see cref="ParkMotionCommandKind"/> to its fixed MessagePack byte id.
    /// </summary>
    public static class ParkMotionCommandKindIndexTable
    {
        public static byte ToWire(ParkMotionCommandKind value) =>
            value switch
            {
                ParkMotionCommandKind.None => 0,
                ParkMotionCommandKind.Stop => 1,
                ParkMotionCommandKind.Move => 2,
                ParkMotionCommandKind.Dash => 3,
                ParkMotionCommandKind.Jump => 4,
                _ => throw new ArgumentOutOfRangeException(
                    nameof(value),
                    value,
                    "ParkMotionCommandKind has no wire id."
                ),
            };

        public static ParkMotionCommandKind ToDomain(byte id) =>
            id switch
            {
                0 => ParkMotionCommandKind.None,
                1 => ParkMotionCommandKind.Stop,
                2 => ParkMotionCommandKind.Move,
                3 => ParkMotionCommandKind.Dash,
                4 => ParkMotionCommandKind.Jump,
                _ => throw new InvalidDataException($"Unknown ParkMotionCommandKind wire id {id}."),
            };
    }
}
