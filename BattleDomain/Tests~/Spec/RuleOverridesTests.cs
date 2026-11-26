using System.Linq;
using NUnit.Framework;
using UnoChessShared.BattleDomain.Enums;
using UnoChessShared.BattleDomain.Spec;
using UnoChessShared.BattleDomain.Tests.Support;

namespace UnoChessShared.BattleDomain.Tests.Spec
{
    /// <summary>
    /// A unit test for <see cref="RuleSet.WithOverrides(RuleOverrides)"/>.
    /// </summary>
    [TestFixture]
    [Category(TestCategory.Success)]
    public sealed class RuleOverridesTests
    {
        private static EffectSpec FirstEffectOf(RuleSet rules, CardKind kind) =>
            rules.Cards[CardKeys.ForKind(kind)][0];

        [Test]
        public void NullOverrides_KeepTheSameRuleSet()
        {
            var rules = DefaultRuleSets.UnoChessDraw();

            Assert.That(rules.WithOverrides(null), Is.SameAs(rules));
        }

        [Test]
        public void ConstraintOverrides_ReplaceOnlyTheGivenValues()
        {
            var rules = DefaultRuleSets.UnoChessDraw();

            var changed = rules.WithOverrides(
                new RuleOverrides(IsCastlingEnabled: false, HomeRanks: 3)
            );

            Assert.That(changed.Constraints.IsCastlingEnabled, Is.False);
            Assert.That(changed.Constraints.HomeRanks, Is.EqualTo(3));
            Assert.That(changed.Constraints.IsEnPassantEnabled, Is.True);
        }

        [Test]
        public void BudgetOptional_AppliesToEveryBudgetEffectOnly()
        {
            var changed = DefaultRuleSets
                .UnoChessDraw()
                .WithOverrides(new RuleOverrides(IsBudgetOptional: false));

            var budgetEffects = changed
                .Cards.Values.SelectMany(effects => effects)
                .Where(e => e.Type.IsBudget())
                .ToList();
            Assert.That(budgetEffects, Is.Not.Empty);
            Assert.That(budgetEffects.All(e => !e.IsBudgetOptional), Is.True);
            Assert.That(FirstEffectOf(changed, CardKind.Reverse).IsBudgetOptional, Is.True);
        }

        [Test]
        public void Overrides_LeaveTheBaseRuleSetUnchanged()
        {
            var rules = DefaultRuleSets.UnoChessDraw();

            rules.WithOverrides(new RuleOverrides(HomeRanks: 4, IsBudgetOptional: false));

            Assert.That(rules.Constraints.HomeRanks, Is.EqualTo(2));
            Assert.That(FirstEffectOf(rules, CardKind.Wild).IsBudgetOptional, Is.True);
        }
    }
}
