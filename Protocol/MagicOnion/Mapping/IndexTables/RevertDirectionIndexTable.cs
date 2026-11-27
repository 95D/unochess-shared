using System;
using System.IO;
using UnoChessShared.BattleDomain.Enums;

namespace UnoChessShared.Protocol.Mapping.IndexTables
{
    /// <summary>
    /// A wire id table mapping <see cref="RevertDirection"/> to its fixed MessagePack byte id.
    /// </summary>
    public static class RevertDirectionIndexTable
    {
        public static byte ToWire(RevertDirection value) =>
            value switch
            {
                RevertDirection.Rewind => 0,
                RevertDirection.Replay => 1,
                _ => throw new ArgumentOutOfRangeException(
                    nameof(value),
                    value,
                    "RevertDirection has no wire id."
                ),
            };

        public static RevertDirection ToDomain(byte id) =>
            id switch
            {
                0 => RevertDirection.Rewind,
                1 => RevertDirection.Replay,
                _ => throw new InvalidDataException($"Unknown RevertDirection wire id {id}."),
            };
    }
}
