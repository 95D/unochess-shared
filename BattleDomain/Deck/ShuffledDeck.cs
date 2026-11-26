using System;
using System.Collections.Generic;
using System.Linq;
using UnoChessShared.BattleDomain.Model;
using UnoChessShared.Utility.Randomness;

namespace UnoChessShared.BattleDomain.Deck
{
    /// <summary>
    /// A seeded shuffled deck source that reshuffles the discard pile with a newly derived seed whenever the draw pile runs out.
    /// </summary>
    internal sealed class ShuffledDeck : IDeckSource
    {
        private readonly List<Card> _draw;
        private readonly List<Card> _discard = new List<Card>();
        private DeterministicRandom _rng;

        public ShuffledDeck(IEnumerable<Card> cards, int seed)
        {
            _draw = cards.ToList();
            TotalCount = _draw.Count;
            _rng = new DeterministicRandom(seed);
            _rng.Shuffle(_draw);
        }

        public int Remaining => _draw.Count;
        public int TotalCount { get; }

        public Card Draw()
        {
            if (_draw.Count == 0)
            {
                if (_discard.Count == 0)
                    throw new InvalidOperationException("Deck is empty.");
                _draw.AddRange(_discard);
                _discard.Clear();
                // Derived from the current stream, so a match stays reproducible from its first seed
                _rng = new DeterministicRandom((int)_rng.NextUInt());
                _rng.Shuffle(_draw);
            }
            var top = _draw[_draw.Count - 1];
            _draw.RemoveAt(_draw.Count - 1);
            return top;
        }

        public void Discard(Card card) => _discard.Add(card);
    }
}
