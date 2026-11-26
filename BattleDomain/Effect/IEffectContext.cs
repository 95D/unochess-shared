using UnoChessShared.BattleDomain.Enums;

namespace UnoChessShared.BattleDomain.Effect
{
    /// <summary>
    /// A narrow engine facade through which effects request changes without touching engine internals.
    /// </summary>
    internal interface IEffectContext
    {
        void GrantBudget(BudgetKind kind, int count, BudgetOptions options);

        void RevertPreviousCard();
    }
}
