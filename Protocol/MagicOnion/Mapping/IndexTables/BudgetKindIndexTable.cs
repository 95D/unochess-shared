using System;
using System.IO;
using UnoChessShared.BattleDomain.Enums;

namespace UnoChessShared.Protocol.Mapping.IndexTables
{
    /// <summary>
    /// A wire id table mapping <see cref="BudgetKind"/> to its fixed MessagePack byte id.
    /// </summary>
    public static class BudgetKindIndexTable
    {
        public static byte ToWire(BudgetKind value) =>
            value switch
            {
                BudgetKind.None => 0,
                BudgetKind.Move => 1,
                BudgetKind.Summon => 2,
                BudgetKind.Swap => 3,
                _ => throw new ArgumentOutOfRangeException(
                    nameof(value),
                    value,
                    "BudgetKind has no wire id."
                ),
            };

        public static BudgetKind ToDomain(byte id) =>
            id switch
            {
                0 => BudgetKind.None,
                1 => BudgetKind.Move,
                2 => BudgetKind.Summon,
                3 => BudgetKind.Swap,
                _ => throw new InvalidDataException($"Unknown BudgetKind wire id {id}."),
            };
    }
}
