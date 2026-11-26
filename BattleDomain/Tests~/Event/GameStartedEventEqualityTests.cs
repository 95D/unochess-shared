using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using NUnit.Framework;
using UnoChessShared.BattleDomain.Enums;
using UnoChessShared.BattleDomain.Event;
using UnoChessShared.BattleDomain.Model;
using UnoChessShared.BattleDomain.Spec;
using UnoChessShared.BattleDomain.Tests.Support;

namespace UnoChessShared.BattleDomain.Tests.Event
{
    /// <summary>
    /// A unit test for <see cref="GameStartedEvent"/> equality.
    /// </summary>
    [TestFixture]
    [Category(TestCategory.Success)]
    public sealed class GameStartedEventEqualityTests
    {
        /// <summary>
        /// Builds fresh pieces and constraints on every call, so equal events never share them.
        /// </summary>
        private static GameStartedEvent Started(
            long seq = 1,
            string ruleSetId = "uno-chess-draw",
            PlayerColor firstPlayer = PlayerColor.White,
            int pieceCount = 32,
            int deckCount = 100,
            int homeRanks = 2
        ) =>
            new GameStartedEvent(
                seq,
                ruleSetId,
                firstPlayer,
                BoardState.CreateStandard().BoardPieces.Take(pieceCount).ToImmutableArray(),
                deckCount,
                new ConstraintSpec { HomeRanks = homeRanks }
            );

        /// <summary>
        /// One case per field: an event that differs from the default in that field only.
        /// </summary>
        private static IEnumerable<TestCaseData> OneFieldChanged()
        {
            yield return Case("Seq", Started(seq: 2));
            yield return Case("RuleSetId", Started(ruleSetId: "other"));
            yield return Case("FirstPlayer", Started(firstPlayer: PlayerColor.Black));
            yield return Case("Pieces", Started(pieceCount: 31));
            yield return Case("DeckCount", Started(deckCount: 99));
            yield return Case("Constraints", Started(homeRanks: 3));
        }

        private static TestCaseData Case(string field, GameStartedEvent changed) =>
            new TestCaseData(changed).SetName($"{nameof(GameStartedEvent)}.{field}");

        [Test]
        public void SameContent_IsEqual()
        {
            Assert.That(Started(), Is.EqualTo(Started()));
            Assert.That(Started().GetHashCode(), Is.EqualTo(Started().GetHashCode()));
        }

        [TestCaseSource(nameof(OneFieldChanged))]
        public void OneFieldDiffers_IsNotEqual(GameStartedEvent changed)
        {
            Assert.That(changed, Is.Not.EqualTo(Started()));
        }
    }
}
