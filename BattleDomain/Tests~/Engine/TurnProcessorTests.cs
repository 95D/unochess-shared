using System;
using System.Collections.Immutable;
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
    /// A unit test for <see cref="TurnProcessor"/> on session snapshots with a scripted deck mock.
    /// </summary>
    [TestFixture]
    public sealed class TurnProcessorTests
    {
        private static Type[] TypesOf(ImmutableArray<GameEvent> events) =>
            events.Select(e => e.GetType()).ToArray();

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

        private BattleSession NotBegun() =>
            new BattleSession(DefaultRuleSets.UnoChessDraw(), _deck);

        /// <summary>
        /// Black's turn 1 on the standard board awaits actions of the budget under <see cref="DecisionId"/>, unique per piece.
        /// The deck feeds the next turns.
        /// </summary>
        private BattleSession BlackAwaiting(
            BudgetKind budget,
            int count = 1,
            bool isBudgetOptional = true
        )
        {
            var session = AtTurnStart(PlayerColor.Black, Card.CreateNumber(count));
            session.Turn = session
                .Turn.GrantBudget(budget, count, new BudgetOptions(true, isBudgetOptional))
                .AwaitAction(DecisionId);
            return session;
        }

        /// <summary>
        /// Black's turn 1 awaits a move whose single action is already spent; the deck feeds the next turns.
        /// </summary>
        private BattleSession BlackWithBudgetSpent()
        {
            var session = BlackAwaiting(BudgetKind.Move);
            session.Turn = session.Turn.SpendAction();
            return session;
        }

        [Test]
        [Category(TestCategory.Success)]
        public void RunTurnsFrom_DrawsAndGrantsTheBudget_ThenAwaitsAnAction()
        {
            _deck.Draw().Returns(Card.CreateNumber(2));
            _deck.Remaining.Returns(39);
            var session = NotBegun();

            new TurnProcessor(session).RunTurnsFrom(PlayerColor.Black);

            var events = session.Events.Flush();
            Assert.That(
                TypesOf(events),
                Is.EqualTo(
                    new[]
                    {
                        typeof(TurnStartedEvent),
                        typeof(CardDrawnEvent),
                        typeof(BudgetGrantedEvent),
                    }
                )
            );
            Assert.That(events.OfType<CardDrawnEvent>().Single().DeckRemaining, Is.EqualTo(39));
            var granted = events.OfType<BudgetGrantedEvent>().Single();
            Assert.That(granted.Kind, Is.EqualTo(BudgetKind.Move));
            Assert.That(granted.Count, Is.EqualTo(2));
            Assert.That(session.Turn.Player, Is.EqualTo(PlayerColor.Black));
            Assert.That(session.Turn.Phase, Is.EqualTo(TurnPhase.AwaitAction));
            Assert.That(
                session.Turn.PendingDecision,
                Is.EqualTo(PendingDecision.ForAction(granted.Seq, PlayerColor.Black))
            );
            _deck.Received(1).Discard(Card.CreateNumber(2));
        }

        [Test]
        [Category(TestCategory.Success)]
        public void RunTurnsFrom_InstantCard_PassesTheTurnAutomatically()
        {
            _deck.Draw().Returns(Card.CreateReverse(), Card.CreateNumber(1));
            var session = NotBegun();

            new TurnProcessor(session).RunTurnsFrom(PlayerColor.Black);

            var events = session.Events.Flush();
            Assert.That(
                TypesOf(events),
                Is.EqualTo(
                    new[]
                    {
                        typeof(TurnStartedEvent),
                        typeof(CardDrawnEvent),
                        typeof(CardRevertedEvent),
                        typeof(TurnEndedEvent),
                        typeof(TurnStartedEvent),
                        typeof(CardDrawnEvent),
                        typeof(BudgetGrantedEvent),
                    }
                )
            );
            Assert.That(
                events.OfType<TurnEndedEvent>().Single().Reason,
                Is.EqualTo(TurnEndReason.InstantEffect)
            );
            Assert.That(session.Turn.Player, Is.EqualTo(PlayerColor.White));
            Assert.That(session.Turn.TurnId, Is.EqualTo(2));
        }

        [Test]
        [Category(TestCategory.Success)]
        public void FirstTurnReverse_EmitsEmptyRevert()
        {
            _deck.Draw().Returns(Card.CreateReverse(), Card.CreateNumber(1));
            var session = NotBegun();

            new TurnProcessor(session).RunTurnsFrom(PlayerColor.Black);

            var revert = session.Events.Flush().OfType<CardRevertedEvent>().Single();
            Assert.That(revert.TargetTurnId, Is.EqualTo(GameStartedEvent.BeforeFirstTurn));
            Assert.That(revert.Direction, Is.EqualTo(RevertDirection.Rewind));
            Assert.That(revert.Ops, Is.Empty);
            Assert.That(session.History.TurnLogs[0].CardLog.IsRevert, Is.True);
        }

        [Test]
        [Category(TestCategory.Success)]
        public void RunTurnsFrom_BudgetWithNoLegalAction_EndsThatTurn()
        {
            _deck.Draw().Returns(Card.CreateDraw2(), Card.CreateNumber(1));
            var session = NotBegun();

            new TurnProcessor(session).RunTurnsFrom(PlayerColor.Black);

            var ended = session.Events.Flush().OfType<TurnEndedEvent>().Single();
            Assert.That(ended.Player, Is.EqualTo(PlayerColor.Black));
            Assert.That(ended.Reason, Is.EqualTo(TurnEndReason.NoLegalAction));
            Assert.That(session.Turn.Player, Is.EqualTo(PlayerColor.White));
            Assert.That(session.Turn.Phase, Is.EqualTo(TurnPhase.AwaitAction));
        }

        [Test]
        [Category(TestCategory.Success)]
        public void RunTurnsFrom_NoTurnEverAwaits_StallsTheSession()
        {
            _deck.Draw().Returns(Card.CreateDraw2());
            var session = NotBegun();

            new TurnProcessor(session).RunTurnsFrom(PlayerColor.Black);

            Assert.That(session.IsStalled, Is.True);
            Assert.That(session.IsOver, Is.False);
            Assert.That(session.Turn.Phase, Is.EqualTo(TurnPhase.Ended));
        }

        [Test]
        [Category(TestCategory.Success)]
        public void ContinueAfterAction_BudgetSpent_EndsTheTurnAndRunsTheOpponents()
        {
            _deck.Draw().Returns(Card.CreateNumber(1));
            var session = BlackWithBudgetSpent();

            new TurnProcessor(session).ContinueAfterAction();

            var events = session.Events.Flush();
            var ended = (TurnEndedEvent)events[0];
            Assert.That(ended.Player, Is.EqualTo(PlayerColor.Black));
            Assert.That(ended.Reason, Is.EqualTo(TurnEndReason.BudgetExhausted));
            Assert.That(session.Turn.Player, Is.EqualTo(PlayerColor.White));
            Assert.That(session.Turn.TurnId, Is.EqualTo(2));
            Assert.That(session.Turn.Phase, Is.EqualTo(TurnPhase.AwaitAction));
        }

        [Test]
        [Category(TestCategory.Success)]
        public void ContinueAfterAction_NoLegalActionLeft_EndsTheTurn()
        {
            var session = BlackAwaiting(BudgetKind.Summon);
            _deck.Draw().Returns(Card.CreateNumber(1));

            new TurnProcessor(session).ContinueAfterAction();

            Assert.That(
                session.Events.Flush().OfType<TurnEndedEvent>().First().Reason,
                Is.EqualTo(TurnEndReason.NoLegalAction)
            );
        }

        [Test]
        [Category(TestCategory.Success)]
        public void ContinueAfterAction_BudgetAndLegalActionLeft_KeepsWaiting()
        {
            var session = BlackAwaiting(BudgetKind.Move);
            var turn = session.Turn;

            new TurnProcessor(session).ContinueAfterAction();

            Assert.That(session.Turn, Is.SameAs(turn));
            Assert.That(session.Events.Flush(), Is.Empty);
        }

        /// <summary>
        /// A pending promotion or an ended game leaves the turn as it is, so the caller may continue after every action.
        /// </summary>
        [Test]
        [Category(TestCategory.Success)]
        public void ContinueAfterAction_WhilePromotionIsPendingOrAfterGameOver_DoesNothing()
        {
            var awaitingPromotion = BlackAwaiting(BudgetKind.Move);
            awaitingPromotion.Turn = awaitingPromotion.Turn.AwaitPromotion(
                DecisionId + 1,
                PlayerColor.Black,
                BlackPawnA
            );
            var over = BlackAwaiting(BudgetKind.Move);
            over.FinishGame(PlayerColor.White, GameOverReason.Resign);
            over.Events.Flush();
            var sessions = new[] { awaitingPromotion, over };

            foreach (var session in sessions)
            {
                var turn = session.Turn;

                new TurnProcessor(session).ContinueAfterAction();

                Assert.That(session.Turn, Is.SameAs(turn));
                Assert.That(session.Events.Flush(), Is.Empty);
            }
        }

        /// <summary>
        /// The en passant target comes from the previous card's action ops, here Black's e7-e5.
        /// </summary>
        [Test]
        [Category(TestCategory.Success)]
        public void NextTurn_GetsTheEnPassantThePreviousCardLeft()
        {
            var session = BlackAwaiting(BudgetKind.Move);
            _deck.Draw().Returns(Card.CreateNumber(1));
            var doubleStep = ImmutableArray.Create(
                BoardOps.Move(session.Board.GetById(BlackPawnE), Sq("e5"))
            );
            session.Board = session.Board.ApplyAll(doubleStep);
            session.History = session.History.AddActionOps(doubleStep);
            session.Turn = session.Turn.SpendAction();

            new TurnProcessor(session).ContinueAfterAction();

            var granted = session.Events.Flush().OfType<BudgetGrantedEvent>().Single();
            Assert.That(granted.Player, Is.EqualTo(PlayerColor.White));
            Assert.That(granted.EnPassant.PawnId, Is.EqualTo(BlackPawnE));
            Assert.That(granted.EnPassant.TargetSquare, Is.EqualTo(Sq("e6")));
        }

        [Test]
        [Category(TestCategory.Success)]
        public void EndTurnAndContinue_EndsWithTheReason_AndRunsTheOpponentsTurn()
        {
            var session = BlackAwaiting(BudgetKind.Move);
            _deck.Draw().Returns(Card.CreateNumber(1));

            new TurnProcessor(session).EndTurnAndContinue(TurnEndReason.Timeout);

            var ended = (TurnEndedEvent)session.Events.Flush()[0];
            Assert.That(ended.Reason, Is.EqualTo(TurnEndReason.Timeout));
            Assert.That(session.Turn.Player, Is.EqualTo(PlayerColor.White));
        }

        [Test]
        [Category(TestCategory.Success)]
        public void EndTurnByCommand_WithOptionalBudgetLeft_EndsTheTurnManually()
        {
            var session = BlackAwaiting(BudgetKind.Move, count: 3);
            _deck.Draw().Returns(Card.CreateNumber(1));

            var rejection = new TurnProcessor(session).EndTurnByCommand();

            Assert.That(rejection, Is.EqualTo(CommandRejection.None));
            var ended = (TurnEndedEvent)session.Events.Flush()[0];
            Assert.That(ended.Reason, Is.EqualTo(TurnEndReason.Manual));
            Assert.That(session.Turn.Player, Is.EqualTo(PlayerColor.White));
        }

        [Test]
        [Category(TestCategory.Failure)]
        public void EndTurnByCommand_WithMandatoryBudgetLeft_IsBudgetNotSpent()
        {
            var session = BlackAwaiting(BudgetKind.Move, count: 3, isBudgetOptional: false);
            var turn = session.Turn;

            var rejection = new TurnProcessor(session).EndTurnByCommand();

            Assert.That(rejection, Is.EqualTo(CommandRejection.BudgetNotSpent));
            Assert.That(session.Turn, Is.SameAs(turn));
            Assert.DoesNotThrow(() => session.Events.RequireEmpty());
        }

        [Test]
        [Category(TestCategory.Exception)]
        public void RunTurnsFrom_CardWithoutEffects_Throws()
        {
            _deck.Draw().Returns(Card.CreateSkip());
            var session = NotBegun();

            var ex = Assert.Throws<InvalidOperationException>(() =>
                new TurnProcessor(session).RunTurnsFrom(PlayerColor.Black)
            );
            Assert.That(ex.Message, Does.Contain("has no effects"));
        }
    }
}
