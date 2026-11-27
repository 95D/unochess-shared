using System;
using System.IO;
using UnoChessShared.BattleDomain.Enums;

namespace UnoChessShared.Protocol.Mapping.IndexTables
{
    /// <summary>
    /// A wire id table mapping <see cref="PlayerColor"/> to its fixed MessagePack byte id.
    /// </summary>
    public static class PlayerColorIndexTable
    {
        public static byte ToWire(PlayerColor value) =>
            value switch
            {
                PlayerColor.None => 0,
                PlayerColor.Black => 1,
                PlayerColor.White => 2,
                _ => throw new ArgumentOutOfRangeException(
                    nameof(value),
                    value,
                    "PlayerColor has no wire id."
                ),
            };

        public static PlayerColor ToDomain(byte id) =>
            id switch
            {
                0 => PlayerColor.None,
                1 => PlayerColor.Black,
                2 => PlayerColor.White,
                _ => throw new InvalidDataException($"Unknown PlayerColor wire id {id}."),
            };
    }
}
