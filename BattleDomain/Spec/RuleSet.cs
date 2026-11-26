using System;
using System.Collections.Immutable;
using System.Linq;
using UnoChessShared.BattleDomain.Enums;
using UnoChessShared.Utility.Equality;

namespace UnoChessShared.BattleDomain.Spec
{
    /// <summary>
    /// A data-driven game rule definition, where rule variants swap data instead of engine code.
    /// </summary>
    public sealed record RuleSet
    {
        /// <summary>
        /// The template id of the base rules; overrides applied with <see cref="WithOverrides(RuleOverrides)"/> do not change it.
        /// </summary>
        public string Id { get; init; } = "unnamed";
        public PlayerColor FirstPlayer { get; init; } = PlayerColor.Black;
        public DeckSpec Deck { get; init; } = new DeckSpec();
        public ConstraintSpec Constraints { get; init; } = new ConstraintSpec();

        /// <summary>
        /// Card key (see <see cref="CardKeys"/>) → the effects of that card; a number card falls back from its number key to its kind key.
        /// </summary>
        public ImmutableDictionary<string, ImmutableArray<EffectSpec>> Cards { get; init; } =
            ImmutableDictionary<string, ImmutableArray<EffectSpec>>.Empty;

        public bool Equals(RuleSet other) =>
            other != null
            && Id == other.Id
            && FirstPlayer == other.FirstPlayer
            && Equals(Deck, other.Deck)
            && Equals(Constraints, other.Constraints)
            && ImmutableContentEquality.AreEqual(
                Cards,
                other.Cards,
                ImmutableContentEquality.AreEqual
            );

        public override int GetHashCode() => HashCode.Combine(Id, FirstPlayer, Cards?.Count);

        /// <summary>
        /// A copy with the deck entries replaced by their changed copy.
        /// </summary>
        public RuleSet WithDeckCards(
            Func<ImmutableArray<DeckEntry>, ImmutableArray<DeckEntry>> change
        ) => this with { Deck = Deck with { Cards = change(Deck.Cards) } };

        /// <summary>
        /// A copy with the constraints replaced by their changed copy.
        /// </summary>
        public RuleSet WithConstraints(Func<ConstraintSpec, ConstraintSpec> change) =>
            this with
            {
                Constraints = change(Constraints),
            };

        /// <summary>
        /// A copy with the effects of the card key (see <see cref="CardKeys"/>) replaced by their changed copy;
        /// a key not in <see cref="Cards"/> starts from no effects.
        /// </summary>
        public RuleSet WithCardEffects(
            string cardKey,
            Func<ImmutableArray<EffectSpec>, ImmutableArray<EffectSpec>> change
        )
        {
            var effects = Cards.TryGetValue(cardKey, out var current)
                ? current
                : ImmutableArray<EffectSpec>.Empty;
            return this with { Cards = Cards.SetItem(cardKey, change(effects)) };
        }

        /// <summary>
        /// A copy with the non-null overrides applied, or this rule set itself when overrides is null; it still needs validation.
        /// </summary>
        public RuleSet WithOverrides(RuleOverrides overrides)
        {
            if (overrides == null)
                return this;
            var constraints = Constraints with
            {
                IsCastlingEnabled = overrides.IsCastlingEnabled ?? Constraints.IsCastlingEnabled,
                IsEnPassantEnabled = overrides.IsEnPassantEnabled ?? Constraints.IsEnPassantEnabled,
                HomeRanks = overrides.HomeRanks ?? Constraints.HomeRanks,
            };
            var cards = Cards.ToImmutableDictionary(
                kv => kv.Key,
                kv => kv.Value.Select(effect => WithOverrides(effect, overrides)).ToImmutableArray()
            );
            return this with { Constraints = constraints, Cards = cards };
        }

        private static EffectSpec WithOverrides(EffectSpec effect, RuleOverrides overrides)
        {
            var isOptionalOverridden =
                overrides.IsBudgetOptional.HasValue && effect.Type.IsBudget();
            return effect with
            {
                IsBudgetOptional = isOptionalOverridden
                    ? overrides.IsBudgetOptional.Value
                    : effect.IsBudgetOptional,
            };
        }
    }
}
