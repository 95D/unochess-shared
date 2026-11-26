using System;
using System.Linq;
using NUnit.Framework;
using UnoChessShared.BattleDomain.Effect;
using UnoChessShared.BattleDomain.Enums;
using UnoChessShared.BattleDomain.Model;
using UnoChessShared.BattleDomain.Spec;
using UnoChessShared.BattleDomain.Tests.Support;

namespace UnoChessShared.BattleDomain.Tests.Spec
{
    /// <summary>
    /// A unit test for <see cref="EffectTypeRules"/>.
    /// Checks that the rules and <see cref="EffectFactory"/> agree on every effect type.
    /// </summary>
    [TestFixture]
    public sealed class EffectTypeRulesTests
    {
        private static EffectType[] EveryEffectType() =>
            Enum.GetValues(typeof(EffectType))
                .Cast<EffectType>()
                .Where(t => t != EffectType.None)
                .ToArray();

        [TestCaseSource(nameof(EveryEffectType))]
        [Category(TestCategory.Success)]
        public void EveryEffectType_IsKnownAndCreatable(EffectType type)
        {
            var spec = new EffectSpec(type);

            Assert.That(type.IsKnown(), Is.True);
            Assert.DoesNotThrow(() => EffectFactory.Create(spec, new Card(1, CardKind.Number, 3)));
        }

        [TestCase(EffectType.None)]
        [TestCase((EffectType)99)]
        [Category(TestCategory.Failure)]
        public void MissingOrUndefinedType_IsNotKnown(EffectType type)
        {
            Assert.That(type.IsKnown(), Is.False);
        }
    }
}
