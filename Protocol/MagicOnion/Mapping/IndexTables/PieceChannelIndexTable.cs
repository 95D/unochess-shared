using System;
using System.IO;
using UnoChessShared.BattleDomain.Enums;

namespace UnoChessShared.Protocol.Mapping.IndexTables
{
    /// <summary>
    /// A wire id table mapping <see cref="PieceChannel"/> to its fixed MessagePack byte id.
    /// </summary>
    public static class PieceChannelIndexTable
    {
        public static byte ToWire(PieceChannel value) =>
            value switch
            {
                PieceChannel.None => 0,
                PieceChannel.Board => 1,
                PieceChannel.Captured => 2,
                _ => throw new ArgumentOutOfRangeException(
                    nameof(value),
                    value,
                    "PieceChannel has no wire id."
                ),
            };

        public static PieceChannel ToDomain(byte id) =>
            id switch
            {
                0 => PieceChannel.None,
                1 => PieceChannel.Board,
                2 => PieceChannel.Captured,
                _ => throw new InvalidDataException($"Unknown PieceChannel wire id {id}."),
            };
    }
}
