using System;
using System.IO;
using UnoChessShared.BattleDomain.Enums;

namespace UnoChessShared.Protocol.Mapping.IndexTables
{
    /// <summary>
    /// A wire id table mapping <see cref="GameOverReason"/> to its fixed MessagePack byte id.
    /// </summary>
    public static class GameOverReasonIndexTable
    {
        public static byte ToWire(GameOverReason value) =>
            value switch
            {
                GameOverReason.KingCaptured => 0,
                GameOverReason.Resign => 1,
                GameOverReason.Abandoned => 2,
                GameOverReason.Stalled => 3,
                _ => throw new ArgumentOutOfRangeException(
                    nameof(value),
                    value,
                    "GameOverReason has no wire id."
                ),
            };

        public static GameOverReason ToDomain(byte id) =>
            id switch
            {
                0 => GameOverReason.KingCaptured,
                1 => GameOverReason.Resign,
                2 => GameOverReason.Abandoned,
                3 => GameOverReason.Stalled,
                _ => throw new InvalidDataException($"Unknown GameOverReason wire id {id}."),
            };
    }
}
