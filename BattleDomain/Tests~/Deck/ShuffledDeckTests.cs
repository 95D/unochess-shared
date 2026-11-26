using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnoChessShared.BattleDomain.Deck;
using UnoChessShared.BattleDomain.Enums;
using UnoChessShared.BattleDomain.Model;
using UnoChessShared.BattleDomain.Tests.Support;

namespace UnoChessShared.BattleDomain.Tests.Deck
{
    /// <summary>
    /// A unit test for <see cref="ShuffledDeck"/>.
    /// </summary>
    [TestFixture]
    [Category(TestCategory.Success)]
    public sealed class ShuffledDeckTests
    {
        private static List<Card> Cards(int count) =>
            Enumerable.Range(1, count).Select(i => new Card(i, CardKind.Number, i % 10)).ToList();

        private static List<int> DrawAndDiscard(ShuffledDeck deck, int count)
        {
            var ids = new List<int>();
            for (var i = 0; i < count; i++)
            {
                var card = deck.Draw();
                ids.Add(card.Id);
                deck.Discard(card);
            }
            return ids;
        }

        [Test]
        public void EmptyDrawPile_ReshufflesDiscardPile()
        {
            var cards = Cards(10);
            var deck = new ShuffledDeck(cards, seed: 7);

            var firstRound = DrawAndDiscard(deck, 10);
            var secondRound = DrawAndDiscard(deck, 10);

            Assert.That(secondRound, Is.EquivalentTo(cards.Select(c => c.Id)));
            Assert.That(secondRound, Is.Not.EqualTo(firstRound));
        }

        [Test]
        public void Draw_WithNoCardsLeftAnywhere_Throws()
        {
            var deck = new ShuffledDeck(new List<Card>(), seed: 7);

            var ex = Assert.Throws<InvalidOperationException>(() => deck.Draw());
            Assert.That(ex.Message, Does.Contain("empty"));
        }

        [Test]
        public void SameSeed_GivesSameOrderAcrossReshuffles()
        {
            var first = DrawAndDiscard(new ShuffledDeck(Cards(10), seed: 7), 30);
            var second = DrawAndDiscard(new ShuffledDeck(Cards(10), seed: 7), 30);

            Assert.That(second, Is.EqualTo(first));
        }

        [Test]
        public void DifferentSeeds_GiveDifferentOrders()
        {
            var first = DrawAndDiscard(new ShuffledDeck(Cards(10), seed: 7), 10);
            var second = DrawAndDiscard(new ShuffledDeck(Cards(10), seed: 8), 10);

            Assert.That(second, Is.Not.EqualTo(first));
        }
    }
}
