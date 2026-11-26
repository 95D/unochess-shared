using UnoChessShared.BattleDomain.Enums;

namespace UnoChessShared.BattleDomain.Effect
{
    /// <summary>
    /// A card effect that grants an action budget of one kind (moves, summons or swaps) with its options.
    /// </summary>
    internal sealed class GrantBudgetEffect : IEffect
    {
        private readonly BudgetKind _kind;
        private readonly int _count;
        private readonly BudgetOptions _options;

        public GrantBudgetEffect(BudgetKind kind, int count, BudgetOptions options)
        {
            _kind = kind;
            _count = count;
            _options = options;
        }

        public void Apply(IEffectContext ctx) => ctx.GrantBudget(_kind, _count, _options);
    }
}
