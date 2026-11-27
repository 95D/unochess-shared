using System;
using System.IO;
using UnoChessShared.BattleDomain.Enums;

namespace UnoChessShared.Protocol.Mapping.IndexTables
{
    /// <summary>
    /// A wire id table mapping <see cref="BoardOpType"/> to its fixed MessagePack byte id.
    /// </summary>
    public static class BoardOpTypeIndexTable
    {
        public static byte ToWire(BoardOpType value) =>
            value switch
            {
                BoardOpType.Move => 0,
                BoardOpType.Remove => 1,
                BoardOpType.Restore => 2,
                BoardOpType.ChangeType => 3,
                BoardOpType.ChangeOwner => 4,
                BoardOpType.Swap => 5,
                _ => throw new ArgumentOutOfRangeException(
                    nameof(value),
                    value,
                    "BoardOpType has no wire id."
                ),
            };

        public static BoardOpType ToDomain(byte id) =>
            id switch
            {
                0 => BoardOpType.Move,
                1 => BoardOpType.Remove,
                2 => BoardOpType.Restore,
                3 => BoardOpType.ChangeType,
                4 => BoardOpType.ChangeOwner,
                5 => BoardOpType.Swap,
                _ => throw new InvalidDataException($"Unknown BoardOpType wire id {id}."),
            };
    }
}
