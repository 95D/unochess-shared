using System;
using UnoChessShared.BattleDomain.Model;
using UnoChessShared.BattleDomain.Spec;

namespace UnoChessShared.BattleDomain.Effect
{
    /// <summary>
    /// A factory that turns EffectSpec data into IEffect behavior, where new effect primitives are registered (and named in EffectType).
    /// </summary>
    internal static class EffectFactory
    {
        public static IEffect Create(EffectSpec spec, Card card)
        {
            if (spec.Type.TryGetBudgetKind(out var kind))
                return new GrantBudgetEffect(kind, spec.ResolveCount(card), OptionsOf(spec));
            return spec.Type switch
            {
                EffectType.NoOp => new NoOpEffect(),
                EffectType.RevertPreviousCard => new RevertPreviousCardEffect(),
                _ => throw new NotSupportedException($"Unknown effect type '{spec.Type}'."),
            };
        }

        /// <summary>
        /// The budget options the effect type reads; the others stay off.
        /// </summary>
        private static BudgetOptions OptionsOf(EffectSpec spec) =>
            new BudgetOptions(
                spec.Type.HasUniquePerPieceOption() && spec.IsUniquePerPiece,
                spec.IsBudgetOptional
            );
    }
}
