using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using UnoChessShared.BattleDomain.Enums;
using UnoChessShared.BattleDomain.Model;

namespace UnoChessShared.BattleDomain.Spec
{
    /// <summary>
    /// A rule data validator that keeps invalid rules from running; BattleEngine.Create runs it before creating an engine.
    /// </summary>
    public static class RuleSetValidator
    {
        private static readonly EffectSpec DefaultEffect = new EffectSpec();

        public static IReadOnlyList<string> Validate(RuleSet rules)
        {
            if (rules == null)
                throw new ArgumentNullException(nameof(rules));
            var errors = new List<string>();
            if (rules.Deck == null || rules.Deck.Cards.IsDefault)
                errors.Add("The rule set has no deck.");
            if (rules.Constraints == null)
                errors.Add("The rule set has no constraints.");
            else if (rules.Constraints.OwnershipLimits == null)
                errors.Add("The constraints have no ownership limits.");
            var isSide =
                Enum.IsDefined(typeof(PlayerColor), rules.FirstPlayer)
                && rules.FirstPlayer != PlayerColor.None;
            if (!isSide)
                errors.Add($"FirstPlayer must be Black or White (got {(int)rules.FirstPlayer}).");
            if (rules.Cards == null)
                errors.Add("The rule set has no card effects.");
            if (errors.Count > 0)
                return errors;

            var entries = rules.Deck.Cards;
            var knownEntries = entries
                .Where(e => e != null && Enum.IsDefined(typeof(CardKind), e.Kind))
                .ToList();
            ValidateDeck(entries, knownEntries, errors);
            ValidateCardEffects(rules, knownEntries, errors);
            ValidateConstraints(rules.Constraints, errors);
            return errors;
        }

        private static void ValidateDeck(
            ImmutableArray<DeckEntry> entries,
            List<DeckEntry> knownEntries,
            List<string> errors
        )
        {
            foreach (var entry in entries)
            {
                if (entry == null)
                {
                    errors.Add("The deck has an empty entry.");
                    continue;
                }
                if (!Enum.IsDefined(typeof(CardKind), entry.Kind))
                {
                    errors.Add($"Deck entry kind {(int)entry.Kind} is not a card kind.");
                    continue;
                }
                if (entry.Count < 1)
                    errors.Add($"Deck entry '{entry.Key}': count must be at least 1.");
                var isValidValue =
                    entry.Kind == CardKind.Number
                        ? entry.Value >= Card.MinNumberValue && entry.Value <= Card.MaxNumberValue
                        : entry.Value == 0;
                if (!isValidValue)
                    errors.Add(
                        $"Deck entry '{entry.Key}': value {entry.Value} is invalid for {entry.Kind}."
                    );
            }
            var duplicateKeys = knownEntries
                .GroupBy(e => e.Key)
                .Where(g => g.Count() > 1)
                .Select(g => g.Key);
            foreach (var key in duplicateKeys)
                errors.Add($"Deck entry '{key}' is listed more than once.");
            if (!knownEntries.Any(e => e.Count > 0))
                errors.Add("The deck has no cards.");
        }

        private static void ValidateCardEffects(
            RuleSet rules,
            List<DeckEntry> knownEntries,
            List<string> errors
        )
        {
            var dealtFaces = knownEntries
                .Where(e => e.Count > 0)
                .GroupBy(e => (e.Kind, e.Value))
                .Select(g => new Card(0, g.Key.Kind, g.Key.Value));
            var checkedKeys = new HashSet<string>();
            var hasBudgetCard = false;
            foreach (var card in dealtFaces)
            {
                var key = CardKeys.ResolveKey(rules.Cards, card);
                if (key == null)
                {
                    errors.Add(
                        $"Card '{CardKeys.For(card)}' is in the deck but has no effects defined."
                    );
                    continue;
                }
                var effects = rules.Cards[key];
                var isFirstUseOfKey = checkedKeys.Add(key);
                if (effects.IsDefault || effects.Any(e => e == null))
                {
                    if (isFirstUseOfKey)
                        errors.Add($"Card '{key}' has a missing effect entry.");
                    continue;
                }
                if (isFirstUseOfKey)
                    ValidateEffects(key, card.Kind, effects, errors);
                ValidateCardNumberCounts(card, effects, errors);
                hasBudgetCard |= effects.Any(e => e.Type.IsBudget());
            }
            if (!hasBudgetCard)
                errors.Add("No card in the deck grants a budget.");
            foreach (
                var key in rules.Cards.Keys.Where(k => !checkedKeys.Contains(k)).OrderBy(k => k)
            )
                errors.Add($"Card '{key}' has effects but no card in the deck uses them.");
        }

        private static void ValidateEffects(
            string key,
            CardKind kind,
            ImmutableArray<EffectSpec> effects,
            List<string> errors
        )
        {
            foreach (var e in effects)
            {
                if (!e.Type.IsKnown())
                {
                    errors.Add(
                        e.Type == EffectType.None
                            ? $"Card '{key}': an effect has no type."
                            : $"Card '{key}': effect type {(int)e.Type} is not defined."
                    );
                    continue;
                }
                foreach (var option in MisplacedOptions(e))
                    errors.Add($"Card '{key}': '{option}' does not apply to '{e.Type}'.");
                if (!Enum.IsDefined(typeof(EffectCountSource), e.CountSource))
                {
                    errors.Add($"Card '{key}': count source {(int)e.CountSource} is not defined.");
                    continue;
                }
                var isCardNumberCountOnNonNumberCard =
                    e.CountSource == EffectCountSource.CardNumber && kind != CardKind.Number;
                if (isCardNumberCountOnNonNumberCard)
                {
                    errors.Add(
                        $"Card '{key}': {nameof(EffectCountSource.CardNumber)} count is only allowed for number cards."
                    );
                    continue;
                }
                var isFixedBudgetBelowOne =
                    e.Type.IsBudget() && e.CountSource == EffectCountSource.Fixed && e.Count < 1;
                if (isFixedBudgetBelowOne)
                    errors.Add(
                        $"Card '{key}': '{e.Type}' count must be at least 1 (got {e.Count})."
                    );
            }
            if (effects.Count(e => e.Type.IsBudget()) > 1)
                errors.Add($"Card '{key}': at most one budget effect is allowed.");
            if (effects.Count(e => e.Type == EffectType.RevertPreviousCard) > 1)
                errors.Add(
                    $"Card '{key}': at most one '{EffectType.RevertPreviousCard}' effect is allowed."
                );
        }

        /// <summary>
        /// A card-number budget count depends on the face, so each dealt number face is checked on its own.
        /// </summary>
        private static void ValidateCardNumberCounts(
            Card card,
            ImmutableArray<EffectSpec> effects,
            List<string> errors
        )
        {
            if (card.Kind != CardKind.Number)
                return;
            foreach (var e in effects)
            {
                var isCardNumberBudget =
                    e.Type.IsBudget() && e.CountSource == EffectCountSource.CardNumber;
                if (isCardNumberBudget && card.Value < 1)
                    errors.Add(
                        $"Card '{CardKeys.For(card)}': '{e.Type}' count must be at least 1 (got {card.Value})."
                    );
            }
        }

        /// <summary>
        /// Options set away from their default on an effect type that never reads them; the engine would ignore them silently.
        /// </summary>
        private static IEnumerable<string> MisplacedOptions(EffectSpec effect)
        {
            var isUniquePerPieceMisplaced =
                !effect.Type.HasUniquePerPieceOption()
                && effect.IsUniquePerPiece != DefaultEffect.IsUniquePerPiece;
            if (isUniquePerPieceMisplaced)
                yield return nameof(EffectSpec.IsUniquePerPiece);
            var isCountIgnoredByCardNumber =
                effect.CountSource == EffectCountSource.CardNumber
                && effect.Count != DefaultEffect.Count;
            if (isCountIgnoredByCardNumber)
                yield return nameof(EffectSpec.Count);
            if (effect.Type.IsBudget())
                yield break;
            if (effect.IsBudgetOptional != DefaultEffect.IsBudgetOptional)
                yield return nameof(EffectSpec.IsBudgetOptional);
            var isFixedCountMisplaced =
                effect.CountSource == EffectCountSource.Fixed
                && effect.Count != DefaultEffect.Count;
            if (isFixedCountMisplaced)
                yield return nameof(EffectSpec.Count);
            if (effect.CountSource != DefaultEffect.CountSource)
                yield return nameof(EffectSpec.CountSource);
        }

        private static void ValidateConstraints(ConstraintSpec constraints, List<string> errors)
        {
            var homeRanks = constraints.HomeRanks;
            if (!ConstraintSpec.IsValidHomeRanks(homeRanks))
                errors.Add(
                    $"HomeRanks must be between {ConstraintSpec.MinHomeRanks} and {ConstraintSpec.MaxHomeRanks} (got {homeRanks})."
                );

            foreach (var type in constraints.OwnershipLimits.Keys)
                if (!Enum.IsDefined(typeof(PieceType), type) || type == PieceType.None)
                    errors.Add(
                        $"OwnershipLimits has a limit for {(int)type}, which is not a piece type."
                    );

            var setup = BoardState.CreateStandard();
            var startingTypes = setup
                .BoardPieces.Where(p => p.Owner == PlayerColor.White)
                .Select(p => p.Type)
                .Distinct();
            foreach (var type in startingTypes)
            {
                var startingCount = setup.Count(PlayerColor.White, type);
                if (!constraints.IsWithinLimit(type, startingCount))
                    errors.Add(
                        $"OwnershipLimits allows fewer {type} pieces than the starting position has ({startingCount})."
                    );
            }
        }
    }
}
