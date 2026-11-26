using System.Collections.Generic;
using UnoChessShared.BattleDomain.Model;
using UnoChessShared.BattleDomain.Spec;

namespace UnoChessShared.BattleDomain.Deck
{
    /// <summary>
    /// A deck factory that deals any deck composition as a shuffled deck, seeded so a match can be reproduced.
    /// </summary>
    public sealed class DeckFactory : IDeckFactory
    {
        private readonly int _seed;

        public DeckFactory(int seed)
        {
            _seed = seed;
        }

        /// <summary>
        /// A shuffled deck holding exactly the cards of the spec.
        /// </summary>
        public IDeckSource Create(DeckSpec spec) => new ShuffledDeck(BuildCards(spec), _seed);

        private static List<Card> BuildCards(DeckSpec spec)
        {
            var cards = new List<Card>();
            var id = 1;
            foreach (var entry in spec.Cards)
                for (var i = 0; i < entry.Count; i++)
                    cards.Add(new Card(id++, entry.Kind, entry.Value));
            return cards;
        }
    }
}
