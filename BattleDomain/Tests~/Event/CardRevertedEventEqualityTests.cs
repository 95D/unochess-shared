using System.Collections.Generic;
using System.Collections.Immutable;
using NUnit.Framework;
using UnoChessShared.BattleDomain.Enums;
using UnoChessShared.BattleDomain.Event;
using UnoChessShared.BattleDomain.Model;
using UnoChessShared.BattleDomain.Tests.Support;
using static UnoChessShared.BattleDomain.Tests.Support.TestBoard;

namespace UnoChessShared.BattleDomain.Tests.Event
{
    /// <summary>
    /// A unit test for <see cref="CardRevertedEvent"/> equality.
    /// </summary>
    [TestFixture]
    [Category(TestCategory.Success)]
    public sealed class CardRevertedEventEqualityTests
    {
        /// <summary>
        /// Builds a fresh ops array on every call, so equal events never share one.
        /// </summary>
        private static CardRevertedEvent Reverted(
            long seq = 7,
            int turnId = 2,
            PlayerColor player = PlayerColor.Black,
            int targetTurnId = 1,
            RevertDirection direction = RevertDirection.Rewind,
            string to = "a3"
        ) =>
            new CardRevertedEvent(
                seq,
                turnId,
                player,
                targetTurnId,
                direction,
                ImmutableArray.Create(
                    BoardOps.Move(BoardState.CreateStandard().GetById(WhitePawnA), Sq(to))
                )
            );

        /// <summary>
        /// One case per field: an event that differs from the default in that field only.
        /// </summary>
        private static IEnumerable<TestCaseData> OneFieldChanged()
        {
            yield return Case("Seq", Reverted(seq: 8));
            yield return Case("TurnId", Reverted(turnId: 3));
            yield return Case("Player", Reverted(player: PlayerColor.White));
            yield return Case("TargetTurnId", Reverted(targetTurnId: 0));
            yield return Case("Direction", Reverted(direction: RevertDirection.Replay));
            yield return Case("Ops", Reverted(to: "a4"));
        }

        private static TestCaseData Case(string field, CardRevertedEvent changed) =>
            new TestCaseData(changed).SetName($"{nameof(CardRevertedEvent)}.{field}");

        [Test]
        public void SameContent_IsEqual()
        {
            Assert.That(Reverted(), Is.EqualTo(Reverted()));
            Assert.That(Reverted().GetHashCode(), Is.EqualTo(Reverted().GetHashCode()));
        }

        [TestCaseSource(nameof(OneFieldChanged))]
        public void OneFieldDiffers_IsNotEqual(CardRevertedEvent changed)
        {
            Assert.That(changed, Is.Not.EqualTo(Reverted()));
        }
    }
}
