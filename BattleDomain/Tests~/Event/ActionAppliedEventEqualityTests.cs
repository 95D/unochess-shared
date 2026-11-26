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
    /// A unit test for <see cref="ActionAppliedEvent"/> equality.
    /// </summary>
    [TestFixture]
    [Category(TestCategory.Success)]
    public sealed class ActionAppliedEventEqualityTests
    {
        /// <summary>
        /// Builds a fresh ops array on every call, so equal events never share one.
        /// </summary>
        private static ActionAppliedEvent Applied(
            long seq = 5,
            int turnId = 1,
            PlayerColor player = PlayerColor.White,
            ActionKind kind = ActionKind.Move,
            string to = "a3",
            int remainingBudget = 2
        ) =>
            new ActionAppliedEvent(
                seq,
                turnId,
                player,
                kind,
                ImmutableArray.Create(
                    BoardOps.Move(BoardState.CreateStandard().GetById(WhitePawnA), Sq(to))
                ),
                remainingBudget
            );

        /// <summary>
        /// One case per field: an event that differs from the default in that field only.
        /// </summary>
        private static IEnumerable<TestCaseData> OneFieldChanged()
        {
            yield return Case("Seq", Applied(seq: 6));
            yield return Case("TurnId", Applied(turnId: 2));
            yield return Case("Player", Applied(player: PlayerColor.Black));
            yield return Case("Kind", Applied(kind: ActionKind.Summon));
            yield return Case("Ops", Applied(to: "a4"));
            yield return Case("RemainingBudget", Applied(remainingBudget: 1));
        }

        private static TestCaseData Case(string field, ActionAppliedEvent changed) =>
            new TestCaseData(changed).SetName($"{nameof(ActionAppliedEvent)}.{field}");

        [Test]
        public void SameContent_IsEqual()
        {
            Assert.That(Applied(), Is.EqualTo(Applied()));
            Assert.That(Applied().GetHashCode(), Is.EqualTo(Applied().GetHashCode()));
        }

        [TestCaseSource(nameof(OneFieldChanged))]
        public void OneFieldDiffers_IsNotEqual(ActionAppliedEvent changed)
        {
            Assert.That(changed, Is.Not.EqualTo(Applied()));
        }
    }
}
