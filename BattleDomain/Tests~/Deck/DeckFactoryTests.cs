using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using NUnit.Framework;
using UnoChessShared.BattleDomain.Deck;
using UnoChessShared.BattleDomain.Enums;
using UnoChessShared.BattleDomain.Model;
using UnoChessShared.BattleDomain.Spec;
using UnoChessShared.BattleDomain.Tests.Support;

namespace UnoChessShared.BattleDomain.Tests.Deck
{
    /// <summary>
    /// A unit test for <see cref="DeckFactory"/>.
    /// </summary>
    [TestFixture]
    [Category(TestCategory.Success)]
    public sealed class DeckFactoryTests
    {
        private static List<Card> DrawAll(IDeckSource deck) =>
            Enumerable.Range(0, deck.TotalCount).Select(_ => deck.Draw()).ToList();

        [Test]
        public void Create_ExpandsEachEntryByItsCount()
        {
            var spec = new DeckSpec
            {
                Cards = ImmutableArray.Create(
                    new DeckEntry(CardKind.Number, 3, 2),
                    new DeckEntry(CardKind.Wild, 0, 1)
                ),
            };

            var cards = DrawAll(new DeckFactory(seed: 7).Create(spec));

            Assert.That(
                cards.Select(CardKeys.For),
                Is.EquivalentTo(new[] { "Number3", "Number3", "Wild" })
            );
        }

        [Test]
        public void Create_DefaultDeck_DealsEveryCardOnceWithSequentialIds()
        {
            var spec = DefaultRuleSets.UnoChessDraw().Deck;

            var cards = DrawAll(new DeckFactory(seed: 7).Create(spec));

            var cardCount = spec.Cards.Sum(e => e.Count);
            Assert.That(cards.Select(c => c.Id), Is.EquivalentTo(Enumerable.Range(1, cardCount)));
        }

        [Test]
        public void Create_EmptySpec_IsEmptyDeck()
        {
            Assert.That(new DeckFactory(seed: 7).Create(new DeckSpec()).TotalCount, Is.EqualTo(0));
        }
    }
}
