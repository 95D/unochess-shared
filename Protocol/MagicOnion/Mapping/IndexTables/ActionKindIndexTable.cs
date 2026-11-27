using System;
using System.IO;
using UnoChessShared.BattleDomain.Enums;

namespace UnoChessShared.Protocol.Mapping.IndexTables
{
    /// <summary>
    /// A wire id table mapping <see cref="ActionKind"/> to its fixed MessagePack byte id.
    /// </summary>
    public static class ActionKindIndexTable
    {
        public static byte ToWire(ActionKind value) =>
            value switch
            {
                ActionKind.Move => 0,
                ActionKind.Summon => 1,
                ActionKind.Swap => 2,
                ActionKind.Promotion => 3,
                _ => throw new ArgumentOutOfRangeException(
                    nameof(value),
                    value,
                    "ActionKind has no wire id."
                ),
            };

        public static ActionKind ToDomain(byte id) =>
            id switch
            {
                0 => ActionKind.Move,
                1 => ActionKind.Summon,
                2 => ActionKind.Swap,
                3 => ActionKind.Promotion,
                _ => throw new InvalidDataException($"Unknown ActionKind wire id {id}."),
            };
    }
}
