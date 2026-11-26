using System;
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
    /// A unit test for <see cref="RuleSetValidator"/>.
    /// </summary>
    [TestFixture]
    public sealed class RuleSetValidatorTests
    {
        [Test]
        [Category(TestCategory.Success)]
        public void DefaultRuleSet_IsValid()
        {
            Assert.That(RuleSetValidator.Validate(DefaultRuleSets.UnoChessDraw()), Is.Empty);
        }

        [Test]
        [Category(TestCategory.Failure)]
        public void MissingConstraints_IsReported()
        {
            var rules = DefaultRuleSets.UnoChessDraw() with { Constraints = null };

            Assert.That(
                RuleSetValidator.Validate(rules),
                Has.Some.EqualTo("The rule set has no constraints.")
            );
        }

        [TestCase(ConstraintSpec.MinHomeRanks - 1)]
        [TestCase(ConstraintSpec.MaxHomeRanks + 1)]
        [Category(TestCategory.Failure)]
        public void HomeRanksOutOfRange_IsReported(int homeRanks)
        {
            var rules = DefaultRuleSets
                .UnoChessDraw()
                .WithConstraints(c => c with { HomeRanks = homeRanks });

            Assert.That(
                RuleSetValidator.Validate(rules),
                Has.Some.EqualTo($"HomeRanks must be between 1 and 4 (got {homeRanks}).")
            );
        }

        [Test]
        [Category(TestCategory.Failure)]
        public void DeckCardWithoutEffects_IsReported()
        {
            var rules = DefaultRuleSets.UnoChessDraw();
            rules = rules with { Cards = rules.Cards.Remove(CardKeys.ForKind(CardKind.Wild)) };

            Assert.That(
                RuleSetValidator.Validate(rules),
                Has.Some.EqualTo("Card 'Wild' is in the deck but has no effects defined.")
            );
        }

        [TestCase(CardKind.Number, 10, 1, "Deck entry 'Number10': value 10 is invalid for Number.")]
        [TestCase(CardKind.Skip, 2, 0, "Deck entry 'Skip': value 2 is invalid for Skip.")]
        [TestCase(CardKind.Skip, 0, 0, "Deck entry 'Skip': count must be at least 1.")]
        [Category(TestCategory.Failure)]
        public void InvalidDeckEntry_IsReported(
            CardKind kind,
            int value,
            int count,
            string expected
        )
        {
            var rules = DefaultRuleSets
                .UnoChessDraw()
                .WithDeckCards(d => d.Add(new DeckEntry(kind, value, count)));

            Assert.That(RuleSetValidator.Validate(rules), Has.Some.EqualTo(expected));
        }

        [Test]
        [Category(TestCategory.Failure)]
        public void DuplicateDeckEntry_IsReported()
        {
            var rules = DefaultRuleSets
                .UnoChessDraw()
                .WithDeckCards(d => d.Add(new DeckEntry(CardKind.Wild, 0, 1)));

            Assert.That(RuleSetValidator.Validate(rules), Has.Some.Contains("more than once"));
        }

        [Test]
        [Category(TestCategory.Failure)]
        public void CardNumberCountOnNonNumberCard_IsReported()
        {
            var rules = DefaultRuleSets
                .UnoChessDraw()
                .WithCardEffects(CardKeys.ForKind(CardKind.Draw2), e =>
                    e.SetItem(0, e[0] with { CountSource = EffectCountSource.CardNumber })
                );

            Assert.That(
                RuleSetValidator.Validate(rules),
                Has.Some.EqualTo("Card 'Draw2': CardNumber count is only allowed for number cards.")
            );
        }

        [Test]
        [Category(TestCategory.Failure)]
        public void CardWithTwoReverseEffects_IsReported()
        {
            var rules = DefaultRuleSets
                .UnoChessDraw()
                .WithCardEffects(CardKeys.ForKind(CardKind.Reverse), e =>
                    e.Add(new EffectSpec(EffectType.RevertPreviousCard))
                );

            Assert.That(
                RuleSetValidator.Validate(rules),
                Has.Some.Contains("at most one 'RevertPreviousCard'")
            );
        }

        private static IEnumerable<TestCaseData> MisplacedOptions()
        {
            yield return new TestCaseData(
                CardKind.Draw2,
                (Func<EffectSpec, EffectSpec>)(e => e with { IsUniquePerPiece = false }),
                nameof(EffectSpec.IsUniquePerPiece)
            );
            yield return new TestCaseData(
                CardKind.Reverse,
                (Func<EffectSpec, EffectSpec>)(e => e with { IsBudgetOptional = false }),
                nameof(EffectSpec.IsBudgetOptional)
            );
            yield return new TestCaseData(
                CardKind.Reverse,
                (Func<EffectSpec, EffectSpec>)(e => e with { Count = 3 }),
                nameof(EffectSpec.Count)
            );
        }

        [TestCaseSource(nameof(MisplacedOptions))]
        [Category(TestCategory.Failure)]
        public void OptionOnEffectThatIgnoresIt_IsReported(
            CardKind kind,
            Func<EffectSpec, EffectSpec> change,
            string option
        )
        {
            var rules = DefaultRuleSets
                .UnoChessDraw()
                .WithCardEffects(CardKeys.ForKind(kind), e => e.SetItem(0, change(e[0])));

            Assert.That(
                RuleSetValidator.Validate(rules),
                Has.Some.Contains($"'{option}' does not apply to")
            );
        }

        [Test]
        [Category(TestCategory.Failure)]
        public void MissingOwnershipLimits_IsReported()
        {
            var rules = DefaultRuleSets
                .UnoChessDraw()
                .WithConstraints(c => c with { OwnershipLimits = null });

            Assert.That(
                RuleSetValidator.Validate(rules),
                Has.Some.EqualTo("The constraints have no ownership limits.")
            );
        }

        [Test]
        [Category(TestCategory.Failure)]
        public void OwnershipLimitBelowStartingPosition_IsReported()
        {
            var rules = DefaultRuleSets
                .UnoChessDraw()
                .WithConstraints(c =>
                    c with
                    {
                        OwnershipLimits = c.OwnershipLimits.SetItem(PieceType.Queen, 0),
                    }
                );

            Assert.That(
                RuleSetValidator.Validate(rules),
                Has.Some.Contains("allows fewer Queen pieces than the starting position has (1)")
            );
        }

        [Test]
        [Category(TestCategory.Failure)]
        public void DeckWithoutBudgetCard_IsReported()
        {
            var rules = DefaultRuleSets
                .UnoChessDraw()
                .WithDeckCards(d => ImmutableArray.Create(new DeckEntry(CardKind.Number, 0, 4)));

            Assert.That(
                RuleSetValidator.Validate(rules),
                Has.Some.EqualTo("No card in the deck grants a budget.")
            );
        }

        [TestCase((PlayerColor)99)]
        [TestCase(PlayerColor.None)]
        [Category(TestCategory.Failure)]
        public void FirstPlayerNotASide_IsReported(PlayerColor firstPlayer)
        {
            var rules = DefaultRuleSets.UnoChessDraw() with { FirstPlayer = firstPlayer };

            Assert.That(
                RuleSetValidator.Validate(rules),
                Has.Some.EqualTo($"FirstPlayer must be Black or White (got {(int)firstPlayer}).")
            );
        }

        [Test]
        [Category(TestCategory.Failure)]
        public void EffectWithoutType_IsReported()
        {
            var rules = DefaultRuleSets
                .UnoChessDraw()
                .WithCardEffects(CardKeys.ForKind(CardKind.Draw2), e =>
                    e.SetItem(0, e[0] with { Type = EffectType.None })
                );

            Assert.That(
                RuleSetValidator.Validate(rules),
                Has.Some.EqualTo("Card 'Draw2': an effect has no type.")
            );
        }

        [Test]
        [Category(TestCategory.Failure)]
        public void UndefinedEffectType_IsReported()
        {
            var rules = DefaultRuleSets
                .UnoChessDraw()
                .WithCardEffects(CardKeys.ForKind(CardKind.Draw2), e =>
                    e.SetItem(0, e[0] with { Type = (EffectType)99 })
                );

            Assert.That(
                RuleSetValidator.Validate(rules),
                Has.Some.EqualTo("Card 'Draw2': effect type 99 is not defined.")
            );
        }

        [Test]
        [Category(TestCategory.Failure)]
        public void CardWithoutEffectList_IsReported()
        {
            var rules = DefaultRuleSets.UnoChessDraw();
            rules = rules with
            {
                Cards = rules.Cards.SetItem(
                    CardKeys.ForKind(CardKind.Draw2),
                    default(ImmutableArray<EffectSpec>)
                ),
            };

            Assert.That(
                RuleSetValidator.Validate(rules),
                Has.Some.EqualTo("Card 'Draw2' has a missing effect entry.")
            );
        }

        [Test]
        [Category(TestCategory.Failure)]
        public void UndefinedCountSource_IsReported()
        {
            var rules = DefaultRuleSets
                .UnoChessDraw()
                .WithCardEffects(CardKeys.ForKind(CardKind.Draw2), e =>
                    e.SetItem(0, e[0] with { CountSource = (EffectCountSource)99 })
                );

            Assert.That(
                RuleSetValidator.Validate(rules),
                Has.Some.EqualTo("Card 'Draw2': count source 99 is not defined.")
            );
        }

        [Test]
        [Category(TestCategory.Failure)]
        public void FixedCountNextToCardNumberCount_IsReported()
        {
            var rules = DefaultRuleSets
                .UnoChessDraw()
                .WithCardEffects(CardKeys.ForKind(CardKind.Number), e =>
                    e.SetItem(0, e[0] with { Count = 5 })
                );

            Assert.That(
                RuleSetValidator.Validate(rules).Where(e => e.Contains("'Count' does not apply")),
                Is.EqualTo(new[] { "Card 'Number': 'Count' does not apply to 'GrantMoves'." })
            );
        }

        [Test]
        [Category(TestCategory.Failure)]
        public void CardKeyNoDeckCardUses_IsReported()
        {
            var rules = DefaultRuleSets.UnoChessDraw();
            rules = rules with
            {
                Cards = rules.Cards.Add("Revers", rules.Cards[CardKeys.ForKind(CardKind.Reverse)]),
            };

            Assert.That(
                RuleSetValidator.Validate(rules),
                Is.EqualTo(new[] { "Card 'Revers' has effects but no card in the deck uses them." })
            );
        }

        [Test]
        [Category(TestCategory.Failure)]
        public void FixedBudgetCountBelowOne_IsReported()
        {
            var rules = DefaultRuleSets
                .UnoChessDraw()
                .WithCardEffects(CardKeys.ForKind(CardKind.Wild), e =>
                    e.SetItem(0, e[0] with { Count = 0 })
                );

            Assert.That(
                RuleSetValidator.Validate(rules),
                Has.Some.EqualTo("Card 'Wild': 'GrantSwaps' count must be at least 1 (got 0).")
            );
        }

        [Test]
        [Category(TestCategory.Failure)]
        public void CardNumberCountResolvingToZero_IsReported()
        {
            var rules = DefaultRuleSets.UnoChessDraw();
            rules = rules with { Cards = rules.Cards.Remove(CardKeys.ForNumber(0)) };

            Assert.That(
                RuleSetValidator.Validate(rules),
                Has.Some.EqualTo("Card 'Number0': 'GrantMoves' count must be at least 1 (got 0).")
            );
        }

        [Test]
        [Category(TestCategory.Failure)]
        public void EmptyDeck_IsReported()
        {
            var rules = DefaultRuleSets
                .UnoChessDraw()
                .WithDeckCards(d => ImmutableArray<DeckEntry>.Empty);

            Assert.That(
                RuleSetValidator.Validate(rules),
                Has.Some.EqualTo("The deck has no cards.")
            );
        }
    }
}
