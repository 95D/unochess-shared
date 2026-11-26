using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using NUnit.Framework;
using UnoChessShared.BattleDomain.Enums;
using UnoChessShared.BattleDomain.Spec;
using UnoChessShared.BattleDomain.Tests.Support;

namespace UnoChessShared.BattleDomain.Tests.Spec
{
    /// <summary>
    /// A unit test for <see cref="ConstraintSpec"/> equality.
    /// </summary>
    [TestFixture]
    [Category(TestCategory.Success)]
    public sealed class ConstraintSpecEqualityTests
    {
        [Test]
        public void SeparatelyBuiltOwnershipLimits_AreEqual()
        {
            var limits = new ConstraintSpec().OwnershipLimits;
            var rebuilt = new Dictionary<PieceType, int>();
            foreach (var pair in limits.Reverse())
                rebuilt[pair.Key] = pair.Value;

            Assert.That(
                new ConstraintSpec { OwnershipLimits = rebuilt.ToImmutableDictionary() },
                Is.EqualTo(new ConstraintSpec())
            );
        }
    }
}
