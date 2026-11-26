using System.Collections.Immutable;
using NUnit.Framework;
using UnoChessShared.BattleDomain.Enums;
using UnoChessShared.BattleDomain.Spec;
using UnoChessShared.BattleDomain.Tests.Support;

namespace UnoChessShared.BattleDomain.Tests.Spec
{
    /// <summary>
    /// A unit test for <see cref="DeckSpec"/> equality.
    /// </summary>
    [TestFixture]
    [Category(TestCategory.Success)]
    public sealed class DeckSpecEqualityTests
    {
        private static readonly DeckEntry Three = new DeckEntry(CardKind.Number, 3, 2);
        private static readonly DeckEntry Wild = new DeckEntry(CardKind.Wild, 0, 1);

        [Test]
        public void SeparatelyBuiltDecks_AreEqual()
        {
            var a = new DeckSpec { Cards = ImmutableArray.Create(Three, Wild) };
            var b = new DeckSpec { Cards = ImmutableArray.Create(Three, Wild) };

            Assert.That(a, Is.EqualTo(b));
            Assert.That(a.GetHashCode(), Is.EqualTo(b.GetHashCode()));
        }

        [Test]
        public void DeckEntriesInAnotherOrder_MakeDecksDiffer()
        {
            var deck = new DeckSpec { Cards = ImmutableArray.Create(Three, Wild) };
            var reordered = new DeckSpec { Cards = ImmutableArray.Create(Wild, Three) };

            Assert.That(reordered, Is.Not.EqualTo(deck));
        }
    }
}
