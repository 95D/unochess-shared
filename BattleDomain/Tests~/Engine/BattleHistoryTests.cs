using System;
using System.Collections.Immutable;
using NUnit.Framework;
using UnoChessShared.BattleDomain.Engine;
using UnoChessShared.BattleDomain.Enums;
using UnoChessShared.BattleDomain.Event;
using UnoChessShared.BattleDomain.Model;
using UnoChessShared.BattleDomain.Rule;
using UnoChessShared.BattleDomain.Tests.Support;
using static UnoChessShared.BattleDomain.Tests.Support.TestBoard;

namespace UnoChessShared.BattleDomain.Tests.Engine
{
    /// <summary>
    /// A unit test for <see cref="BattleHistory"/>.
    /// </summary>
    [TestFixture]
    public sealed class BattleHistoryTests
    {
        private static readonly PieceSnapshot Pawn = BoardState
            .CreateStandard()
            .GetById(WhitePawnA);
        private static readonly BoardOp MoveOp = BoardOps.Move(Pawn, Sq("a3"));
        private static readonly BoardOp PromoteOp = BoardOps.ChangeType(
            Pawn with
            {
                Square = Sq("a3"),
                HasMoved = true,
            },
            PieceType.Queen
        );
        private static readonly ImmutableArray<BoardOp> ActionOps = ImmutableArray.Create(
            MoveOp,
            PromoteOp
        );
        private static readonly ImmutableArray<BoardOp> InverseOps = ImmutableArray.Create(
            BoardOps.Inverse(PromoteOp),
            BoardOps.Inverse(MoveOp)
        );

        private static Card NumberCard() => new Card(1, CardKind.Number, 2);

        private static Card ReverseCard() => new Card(2, CardKind.Reverse, 0);

        /// <summary>
        /// A history whose first turn played one card that applied the ops [MoveOp, PromoteOp].
        /// </summary>
        private static BattleHistory HistoryWithAction() =>
            new BattleHistory()
                .Begin(PlayerColor.White)
                .BeginCard(NumberCard())
                .AddActionOps(ActionOps);

        /// <summary>
        /// Opens a turn for the other player that draws a Reverse card, and records the Reverse.
        /// </summary>
        private static BattleHistory BeginReverseTurn(BattleHistory history) =>
            DrawReverse(history.Begin(history.Current.Player.Opponent()));

        private static BattleHistory DrawReverse(BattleHistory history) =>
            history.BeginCard(ReverseCard()).RecordRevert();

        [Test]
        [Category(TestCategory.Success)]
        public void Begin_IssuesTurnIdsFromOneInOrder()
        {
            var first = new BattleHistory().Begin(PlayerColor.White);
            var second = first.Begin(PlayerColor.Black);

            Assert.That(first.Current.TurnId, Is.EqualTo(1));
            Assert.That(second.Current.TurnId, Is.EqualTo(2));
            Assert.That(second.Current.Player, Is.EqualTo(PlayerColor.Black));
            Assert.That(second.TurnLogs, Has.Count.EqualTo(2));
        }

        [Test]
        [Category(TestCategory.Success)]
        public void Changes_LeaveTheHistoryAsItWas()
        {
            var history = HistoryWithAction();

            var reversed = BeginReverseTurn(history);

            Assert.That(history.TurnLogs, Has.Count.EqualTo(1));
            Assert.That(history.CurrentCard.Ops, Is.EqualTo(ActionOps));
            Assert.That(reversed.TurnLogs, Has.Count.EqualTo(2));
        }

        [Test]
        [Category(TestCategory.Exception)]
        public void BeginCard_TwiceInOneTurn_Throws()
        {
            var history = HistoryWithAction();

            Assert.Throws<InvalidOperationException>(() => history.BeginCard(NumberCard()));
        }

        [Test]
        [Category(TestCategory.Success)]
        public void Histories_OfSameChanges_AreEqualByContent()
        {
            var first = BeginReverseTurn(HistoryWithAction());
            var second = BeginReverseTurn(HistoryWithAction());

            Assert.That(second.CurrentCard, Is.Not.SameAs(first.CurrentCard));
            Assert.That(second.CurrentCard, Is.EqualTo(first.CurrentCard));
            Assert.That(
                second.CurrentCard.GetHashCode(),
                Is.EqualTo(first.CurrentCard.GetHashCode())
            );
            Assert.That(second, Is.EqualTo(first));
        }

        [Test]
        [Category(TestCategory.Success)]
        public void Current_BeforeFirstTurn_IsNull()
        {
            Assert.That(new BattleHistory().Current, Is.Null);
        }

        [Test]
        [Category(TestCategory.Success)]
        public void RecordRevert_WithoutPreviousCard_RecordsAnEmptyRewind()
        {
            var history = DrawReverse(new BattleHistory().Begin(PlayerColor.White));

            Assert.That(history.CurrentCard.RevertOps, Is.Empty);
            Assert.That(history.CurrentCard.IsRevert, Is.True);
            Assert.That(
                history.CurrentCard.RevertLog,
                Is.EqualTo(new RevertLog(GameStartedEvent.BeforeFirstTurn, RevertDirection.Rewind))
            );
        }

        [Test]
        [Category(TestCategory.Success)]
        public void RecordRevert_OfNormalCard_RecordsInverseOpsInReverseOrder()
        {
            var history = BeginReverseTurn(HistoryWithAction());

            Assert.That(history.CurrentCard.RevertOps, Is.EqualTo(InverseOps));
            Assert.That(history.CurrentCard.Ops, Is.EqualTo(InverseOps));
            Assert.That(
                history.CurrentCard.RevertLog,
                Is.EqualTo(new RevertLog(1, RevertDirection.Rewind))
            );
        }

        /// <summary>
        /// Each Reverse only inverts the previous card's ops, so a chain alternates between the action's inverse and the action itself.
        /// </summary>
        [Test]
        [Category(TestCategory.Success)]
        public void RecordRevert_AlongChain_AlternatesInverseAndOriginalOps()
        {
            var history = HistoryWithAction();

            for (var i = 1; i <= 4; i++)
            {
                history = BeginReverseTurn(history);
                var isOdd = i % 2 == 1;

                Assert.That(
                    history.CurrentCard.RevertOps,
                    Is.EqualTo(isOdd ? InverseOps : ActionOps)
                );
                Assert.That(
                    history.CurrentCard.RevertLog.Direction,
                    Is.EqualTo(isOdd ? RevertDirection.Rewind : RevertDirection.Replay)
                );
                Assert.That(
                    history.CurrentCard.RevertLog.TargetTurnId,
                    Is.EqualTo(history.Current.TurnId - 1)
                );
            }
        }

        [Test]
        [Category(TestCategory.Success)]
        public void RecordRevert_AfterCardWithoutOps_RevertsNothing()
        {
            var history = HistoryWithAction()
                .Begin(PlayerColor.Black)
                .BeginCard(new Card(3, CardKind.Number, 0));

            history = BeginReverseTurn(history);

            Assert.That(history.CurrentCard.RevertOps, Is.Empty);
            Assert.That(history.CurrentCard.RevertLog.TargetTurnId, Is.EqualTo(2));
        }
    }
}
