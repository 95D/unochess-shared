using System.Collections.Generic;
using System.Collections.Immutable;
using UnoChessShared.BattleDomain.Enums;
using UnoChessShared.BattleDomain.Model;

namespace UnoChessShared.BattleDomain.Spec
{
    /// <summary>
    /// A catalog of built-in rule sets for tests and offline play.
    /// </summary>
    public static class DefaultRuleSets
    {
        /// <summary>
        /// The default UnoChess rules, played with the Uno deck minus Skip.
        /// </summary>
        public static RuleSet UnoChessDraw() =>
            new RuleSet
            {
                Id = "uno-chess-draw",
                FirstPlayer = PlayerColor.Black,
                Deck = new DeckSpec { Cards = UnoDeckWithoutSkip() },
                Cards = new Dictionary<string, ImmutableArray<EffectSpec>>
                {
                    [CardKeys.ForNumber(0)] = ImmutableArray.Create(
                        new EffectSpec(EffectType.NoOp)
                    ),
                    [CardKeys.ForKind(CardKind.Number)] = ImmutableArray.Create(
                        new EffectSpec(
                            EffectType.GrantMoves,
                            EffectCountSource.CardNumber,
                            IsUniquePerPiece: true
                        )
                    ),
                    [CardKeys.ForKind(CardKind.Draw2)] = ImmutableArray.Create(
                        new EffectSpec(EffectType.GrantSummons, Count: 2)
                    ),
                    [CardKeys.ForKind(CardKind.Draw4)] = ImmutableArray.Create(
                        new EffectSpec(EffectType.GrantSummons, Count: 4)
                    ),
                    [CardKeys.ForKind(CardKind.Reverse)] = ImmutableArray.Create(
                        new EffectSpec(EffectType.RevertPreviousCard)
                    ),
                    [CardKeys.ForKind(CardKind.Wild)] = ImmutableArray.Create(
                        new EffectSpec(EffectType.GrantSwaps, Count: 1)
                    ),
                }.ToImmutableDictionary(),
            };

        /// <summary>
        /// The standard 108-card UNO deck minus the 8 Skip cards (100 cards).
        /// </summary>
        public static ImmutableArray<DeckEntry> UnoDeckWithoutSkip()
        {
            var cards = ImmutableArray.CreateBuilder<DeckEntry>();
            cards.Add(new DeckEntry(CardKind.Number, 0, 4));
            for (var value = 1; value <= Card.MaxNumberValue; value++)
                cards.Add(new DeckEntry(CardKind.Number, value, 8));
            cards.Add(new DeckEntry(CardKind.Reverse, 0, 8));
            cards.Add(new DeckEntry(CardKind.Draw2, 0, 8));
            cards.Add(new DeckEntry(CardKind.Wild, 0, 4));
            cards.Add(new DeckEntry(CardKind.Draw4, 0, 4));
            return cards.ToImmutable();
        }
    }
}
