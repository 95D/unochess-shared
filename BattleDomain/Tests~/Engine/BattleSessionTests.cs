using System.Linq;
using NSubstitute;
using NUnit.Framework;
using UnoChessShared.BattleDomain.Deck;
using UnoChessShared.BattleDomain.Effect;
using UnoChessShared.BattleDomain.Engine;
using UnoChessShared.BattleDomain.Enums;
using UnoChessShared.BattleDomain.Event;
using UnoChessShared.BattleDomain.Model;
using UnoChessShared.BattleDomain.Rule;
using UnoChessShared.BattleDomain.Spec;
using UnoChessShared.BattleDomain.Tests.Support;
using static UnoChessShared.BattleDomain.Tests.Support.TestBoard;

namespace UnoChessShared.BattleDomain.Tests.Engine
{
    /// <summary>
    /// A unit test for <see cref="BattleSession"/>.
    /// </summary>
    [TestFixture]
    [Category(TestCategory.Success)]
    public sealed class BattleSessionTests
    {
        private const long DecisionId = 4;

        private IDeckSource _deck;

        [SetUp]
        public void SetUp()
        {
            _deck = Substitute.For<IDeckSource>();
        }

        /// <summary>
        /// Turn 1 of the player has drawn the card and is resolving it, with the history and the turn agreeing on it.
        /// </summary>
        private BattleSession AtTurnStart(PlayerColor player, Card card)
        {
            var session = new BattleSession(DefaultRuleSets.UnoChessDraw(), _deck);
            session.History = session.History.Begin(player).BeginCard(card);
            session.Turn = new TurnContext(
                session.History.Current.TurnId,
                player,
                EnPassantInfo.None
            );
            return session;
        }

        /// <summary>
        /// Black's turn 1 on the standard board awaits one action of the budget.
        /// </summary>
        private BattleSession BlackAwaiting(BudgetKind budget)
        {
            var session = AtTurnStart(PlayerColor.Black, Card.CreateNumber(1));
            session.Turn = session
                .Turn.GrantBudget(budget, 1, new BudgetOptions(true, true))
                .AwaitAction(DecisionId);
            return session;
        }

        [Test]
        public void New_HasTheStandardBoardAndNoTurn()
        {
            var session = new BattleSession(DefaultRuleSets.UnoChessDraw(), _deck);

            Assert.That(
                session.Board.BoardPieces,
                Is.EqualTo(BoardState.CreateStandard().BoardPieces)
            );
            Assert.That(session.Turn, Is.Null);
            Assert.That(session.History.TurnLogs, Is.Empty);
            Assert.That(session.IsOver, Is.False);
            Assert.That(session.IsStalled, Is.False);
            Assert.That(session.HasAnyLegalAction(), Is.False);
        }

        [Test]
        public void EndTurn_EndsTheTurnAndAnnouncesTheReason()
        {
            var session = BlackAwaiting(BudgetKind.Move);

            session.EndTurn(TurnEndReason.Manual);

            Assert.That(session.Turn.Phase, Is.EqualTo(TurnPhase.Ended));
            Assert.That(session.Turn.PendingDecision, Is.Null);
            var ended = (TurnEndedEvent)session.Events.Flush().Single();
            Assert.That(ended.Player, Is.EqualTo(PlayerColor.Black));
            Assert.That(ended.Reason, Is.EqualTo(TurnEndReason.Manual));
        }

        [Test]
        public void FinishGame_EndsTheTurnAndAnnouncesTheWinner()
        {
            var session = BlackAwaiting(BudgetKind.Move);

            session.FinishGame(PlayerColor.Black, GameOverReason.KingCaptured);

            Assert.That(session.IsOver, Is.True);
            Assert.That(session.Winner, Is.EqualTo(PlayerColor.Black));
            Assert.That(session.Turn.Phase, Is.EqualTo(TurnPhase.Ended));
            var over = (GameOverEvent)session.Events.Flush().Single();
            Assert.That(over.Winner, Is.EqualTo(PlayerColor.Black));
            Assert.That(over.Reason, Is.EqualTo(GameOverReason.KingCaptured));
        }

        [Test]
        public void MarkStalled_StallsWithoutEndingTheGame()
        {
            var session = BlackAwaiting(BudgetKind.Move);

            session.MarkStalled();

            Assert.That(session.IsStalled, Is.True);
            Assert.That(session.IsOver, Is.False);
        }

        [TestCase(BudgetKind.Move, true)]
        [TestCase(BudgetKind.Swap, true)]
        [TestCase(BudgetKind.Summon, false)]
        public void HasAnyLegalAction_FollowsTheBudgetOnTheBoard(BudgetKind budget, bool expected)
        {
            var session = BlackAwaiting(budget);

            Assert.That(session.HasAnyLegalAction(), Is.EqualTo(expected));
        }

        [Test]
        public void HasAnyLegalAction_WhilePromotionIsPending_IsFalse()
        {
            var session = BlackAwaiting(BudgetKind.Move);
            session.Turn = session.Turn.AwaitPromotion(
                DecisionId + 1,
                PlayerColor.Black,
                BlackPawnA
            );

            Assert.That(session.HasAnyLegalAction(), Is.False);
            Assert.That(session.HasLegalActionForBudget(), Is.True);
        }
    }
}
