using UnoChessShared.BattleDomain.Enums;

namespace UnoChessShared.BattleDomain.Spec
{
    /// <summary>
    /// What each <see cref="EffectType"/> does: grant an action budget or take effect at once.
    /// </summary>
    public static class EffectTypeRules
    {
        /// <summary>
        /// Whether the engine knows the effect type: a budget effect or an instant one.
        /// </summary>
        public static bool IsKnown(this EffectType type) => type.IsBudget() || IsInstant(type);

        /// <summary>
        /// Whether the effect type grants an action budget (moves, summons or swaps).
        /// </summary>
        public static bool IsBudget(this EffectType type) => type.TryGetBudgetKind(out _);

        /// <summary>
        /// Whether the effect type reads <see cref="EffectSpec.IsUniquePerPiece"/> (move budgets only).
        /// </summary>
        public static bool HasUniquePerPieceOption(this EffectType type) =>
            type == EffectType.GrantMoves;

        public static bool TryGetBudgetKind(this EffectType type, out BudgetKind kind)
        {
            kind = type switch
            {
                EffectType.GrantMoves => BudgetKind.Move,
                EffectType.GrantSummons => BudgetKind.Summon,
                EffectType.GrantSwaps => BudgetKind.Swap,
                _ => BudgetKind.None,
            };
            return kind != BudgetKind.None;
        }

        private static bool IsInstant(EffectType type) =>
            type == EffectType.NoOp || type == EffectType.RevertPreviousCard;
    }
}
