using System;
using System.IO;
using UnoChessShared.BattleDomain.Enums;

namespace UnoChessShared.Protocol.Mapping.IndexTables
{
    /// <summary>
    /// A wire id table mapping <see cref="TurnEndReason"/> to its fixed MessagePack byte id.
    /// </summary>
    public static class TurnEndReasonIndexTable
    {
        public static byte ToWire(TurnEndReason value) =>
            value switch
            {
                TurnEndReason.Manual => 0,
                TurnEndReason.BudgetExhausted => 1,
                TurnEndReason.NoLegalAction => 2,
                TurnEndReason.InstantEffect => 3,
                TurnEndReason.Timeout => 4,
                _ => throw new ArgumentOutOfRangeException(
                    nameof(value),
                    value,
                    "TurnEndReason has no wire id."
                ),
            };

        public static TurnEndReason ToDomain(byte id) =>
            id switch
            {
                0 => TurnEndReason.Manual,
                1 => TurnEndReason.BudgetExhausted,
                2 => TurnEndReason.NoLegalAction,
                3 => TurnEndReason.InstantEffect,
                4 => TurnEndReason.Timeout,
                _ => throw new InvalidDataException($"Unknown TurnEndReason wire id {id}."),
            };
    }
}
