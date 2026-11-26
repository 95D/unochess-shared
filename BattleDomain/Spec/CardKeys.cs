using System.Collections.Generic;
using System.Collections.Immutable;
using UnoChessShared.BattleDomain.Enums;
using UnoChessShared.BattleDomain.Model;

namespace UnoChessShared.BattleDomain.Spec
{
    /// <summary>
    /// A key scheme that maps cards to their RuleSet effect entries (e.g. "Number3", "Draw2").
    /// </summary>
    public static class CardKeys
    {
        public static string ForKind(CardKind kind) => kind.ToString();

        public static string ForNumber(int value) => $"Number{value}";

        /// <summary>
        /// The most specific key for the card: its number key for number cards, otherwise its kind key.
        /// </summary>
        public static string For(Card card) => For(card.Kind, card.Value);

        /// <inheritdoc cref="For(Card)"/>
        public static string For(CardKind kind, int value) =>
            kind == CardKind.Number ? ForNumber(value) : ForKind(kind);

        public static string ResolveKey(
            IReadOnlyDictionary<string, ImmutableArray<EffectSpec>> cards,
            Card card
        )
        {
            var specificKey = For(card);
            if (cards.ContainsKey(specificKey))
                return specificKey;
            var kindKey = ForKind(card.Kind);
            return cards.ContainsKey(kindKey) ? kindKey : null;
        }

        /// <summary>
        /// Looks up this card's effect list in RuleSet.Cards (see <see cref="ResolveKey"/>).
        /// </summary>
        public static bool TryResolve(
            IReadOnlyDictionary<string, ImmutableArray<EffectSpec>> cards,
            Card card,
            out ImmutableArray<EffectSpec> effects
        )
        {
            var key = ResolveKey(cards, card);
            effects = key != null ? cards[key] : default;
            return key != null;
        }
    }
}
