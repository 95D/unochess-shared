using System;
using System.IO;
using UnoChessShared.BattleDomain.Enums;

namespace UnoChessShared.Protocol.Mapping.IndexTables
{
    /// <summary>
    /// A wire id table mapping <see cref="CardKind"/> to its fixed MessagePack byte id.
    /// </summary>
    public static class CardKindIndexTable
    {
        public static byte ToWire(CardKind value) =>
            value switch
            {
                CardKind.Number => 0,
                CardKind.Draw2 => 1,
                CardKind.Draw4 => 2,
                CardKind.Reverse => 3,
                CardKind.Wild => 4,
                CardKind.Skip => 5,
                _ => throw new ArgumentOutOfRangeException(
                    nameof(value),
                    value,
                    "CardKind has no wire id."
                ),
            };

        public static CardKind ToDomain(byte id) =>
            id switch
            {
                0 => CardKind.Number,
                1 => CardKind.Draw2,
                2 => CardKind.Draw4,
                3 => CardKind.Reverse,
                4 => CardKind.Wild,
                5 => CardKind.Skip,
                _ => throw new InvalidDataException($"Unknown CardKind wire id {id}."),
            };
    }
}
