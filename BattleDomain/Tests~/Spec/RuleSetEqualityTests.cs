using NUnit.Framework;
using UnoChessShared.BattleDomain.Enums;
using UnoChessShared.BattleDomain.Spec;
using UnoChessShared.BattleDomain.Tests.Support;

namespace UnoChessShared.BattleDomain.Tests.Spec
{
    /// <summary>
    /// A unit test for <see cref="RuleSet"/> equality.
    /// </summary>
    [TestFixture]
    [Category(TestCategory.Success)]
    public sealed class RuleSetEqualityTests
    {
        [Test]
        public void SeparatelyBuiltDefaultRules_AreEqual()
        {
            var a = DefaultRuleSets.UnoChessDraw();
            var b = DefaultRuleSets.UnoChessDraw();

            Assert.That(a, Is.EqualTo(b));
            Assert.That(a.GetHashCode(), Is.EqualTo(b.GetHashCode()));
        }

        [Test]
        public void ChangedEffect_MakesRulesDiffer()
        {
            var changed = DefaultRuleSets
                .UnoChessDraw()
                .WithCardEffects(CardKeys.ForKind(CardKind.Wild), e =>
                    e.SetItem(0, e[0] with { Count = 2 })
                );

            Assert.That(changed, Is.Not.EqualTo(DefaultRuleSets.UnoChessDraw()));
        }
    }
}
