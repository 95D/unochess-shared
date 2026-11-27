using System;
using System.IO;
using UnoChessShared.BattleDomain.Enums;

namespace UnoChessShared.Protocol.Mapping.IndexTables
{
    /// <summary>
    /// A wire id table mapping <see cref="PieceType"/> to its fixed MessagePack byte id.
    /// </summary>
    public static class PieceTypeIndexTable
    {
        public static byte ToWire(PieceType value) =>
            value switch
            {
                PieceType.None => 0,
                PieceType.King => 1,
                PieceType.Queen => 2,
                PieceType.Rook => 3,
                PieceType.Bishop => 4,
                PieceType.Knight => 5,
                PieceType.Pawn => 6,
                _ => throw new ArgumentOutOfRangeException(
                    nameof(value),
                    value,
                    "PieceType has no wire id."
                ),
            };

        public static PieceType ToDomain(byte id) =>
            id switch
            {
                0 => PieceType.None,
                1 => PieceType.King,
                2 => PieceType.Queen,
                3 => PieceType.Rook,
                4 => PieceType.Bishop,
                5 => PieceType.Knight,
                6 => PieceType.Pawn,
                _ => throw new InvalidDataException($"Unknown PieceType wire id {id}."),
            };
    }
}
