using System;
using System.IO;
using UnoChessShared.ParkDomain.Enums;

namespace UnoChessShared.Protocol.Mapping.IndexTables
{
    /// <summary>
    /// A wire id table mapping <see cref="ParkDiscreteActionKind"/> to its fixed MessagePack byte id.
    /// </summary>
    public static class ParkDiscreteActionKindIndexTable
    {
        public static byte ToWire(ParkDiscreteActionKind value) =>
            value switch
            {
                ParkDiscreteActionKind.None => 0,
                ParkDiscreteActionKind.Dash => 1,
                ParkDiscreteActionKind.Jump => 2,
                _ => throw new ArgumentOutOfRangeException(
                    nameof(value),
                    value,
                    "ParkDiscreteActionKind has no wire id."
                ),
            };

        public static ParkDiscreteActionKind ToDomain(byte id) =>
            id switch
            {
                0 => ParkDiscreteActionKind.None,
                1 => ParkDiscreteActionKind.Dash,
                2 => ParkDiscreteActionKind.Jump,
                _ => throw new InvalidDataException(
                    $"Unknown ParkDiscreteActionKind wire id {id}."
                ),
            };
    }
}
