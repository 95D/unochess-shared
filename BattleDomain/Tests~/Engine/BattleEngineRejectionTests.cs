using System.Linq;
using NSubstitute;
using NUnit.Framework;
using UnoChessShared.BattleDomain.Command;
using UnoChessShared.BattleDomain.Deck;
using UnoChessShared.BattleDomain.Effect;
using UnoChessShared.BattleDomain.Engine;
using UnoChessShared.BattleDomain.Enums;
using UnoChessShared.BattleDomain.Model;
using UnoChessShared.BattleDomain.Rule;
using UnoChessShared.BattleDomain.Spec;
using UnoChessShared.BattleDomain.Tests.Support;
using static UnoChessShared.BattleDomain.Tests.Support.TestBoard;

namespace UnoChessShared.BattleDomain.Tests.Engine
{
    /// <summary>
    /// A unit test for <see cref="BattleEngine"/> with mocked processors.
    /// Covers the rejections the engine decides before any processor runs, and the ones it passes through from them.
    /// </summary>
    [TestFixture]
    [Category(TestCategory.Failure)]
    public sealed class BattleEngineRejectionTests
    {
        private const long DecisionId = 4;

        private IDeckSource _deck;
        private ITurnProcessor _turns;
        private IActionProcessor _actions;

        [SetUp]
        public void SetUp()
        {
            _deck = Substitute.For<IDeckSource>();
            _turns = Substitute.For<ITurnProcessor>();
            _actions = Substitute.For<IActionProcessor>();
        }

        /// <summary>
        /// An engine over the session whose processors are the mocks of this fixture.
        /// </summary>
        private BattleEngine CreateEngine(BattleSession session) =>
            new BattleEngine(session, _turns, _actions);

        /// <summary>
        /// Begun over the session: the mocked turn processor leaves its turn as it is, and the begin calls are cleared.
        /// </summary>
        private BattleEngine BeginEngine(BattleSession session)
        {
            var engine = CreateEngine(session);
            engine.Begin();
            _turns.ClearReceivedCalls();
            return engine;
        }

        private bool HasNoProcessorCalls =>
            !_turns.ReceivedCalls().Any() && !_actions.ReceivedCalls().Any();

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
        /// Turn 1 of the player awaits one action of the budget under <see cref="DecisionId"/>; the board matters only to queries.
        /// </summary>
        private BattleSession Awaiting(PlayerColor player, BudgetKind budget)
        {
            var session = AtTurnStart(player, Card.CreateNumber(1));
            session.Turn = session
                .Turn.GrantBudget(budget, 1, new BudgetOptions(true, true))
                .AwaitAction(DecisionId);
            return session;
        }

        /// <summary>
        /// Turn 1 of the turn player waits for the owner's promotion of the pawn under <see cref="DecisionId"/>.
        /// </summary>
        private BattleSession AwaitingPromotion(
            PlayerColor turnPlayer,
            PlayerColor owner,
            int pawnId
        )
        {
            var session = Awaiting(turnPlayer, BudgetKind.Move);
            session.Turn = session.Turn.AwaitPromotion(DecisionId, owner, pawnId);
            return session;
        }

        /// <summary>
        /// Turn 1 ended and no later turn awaited an action.
        /// </summary>
        private BattleSession Stalled()
        {
            var session = Awaiting(PlayerColor.Black, BudgetKind.Move);
            session.Turn = session.Turn.End();
            session.MarkStalled();
            return session;
        }

        /// <summary>
        /// Black resigned in turn 1; the game-over event is already committed.
        /// </summary>
        private BattleSession Over()
        {
            var session = Awaiting(PlayerColor.Black, BudgetKind.Move);
            session.FinishGame(PlayerColor.White, GameOverReason.Resign);
            session.Events.Flush();
            return session;
        }

        private sealed record UnsupportedCommand : BattleCommand;

        private BattleEngine BlackAwaitingMove() =>
            BeginEngine(Awaiting(PlayerColor.Black, BudgetKind.Move));

        private BattleEngine BlackPawnAwaitingPromotion() =>
            BeginEngine(AwaitingPromotion(PlayerColor.Black, PlayerColor.Black, BlackPawnA));

        /// <summary>
        /// The engine rejected the call itself: no processor ran and no event was committed.
        /// </summary>
        private void AssertRejectedByEngine(EngineResult result, CommandRejection expected)
        {
            Assert.That(result.IsSuccess, Is.False);
            Assert.That(result.Rejection, Is.EqualTo(expected));
            Assert.That(result.Events, Is.Empty);
            Assert.That(HasNoProcessorCalls, Is.True);
        }

        [Test]
        public void Execute_AfterGameOver_IsGameOver()
        {
            var engine = BeginEngine(Over());

            AssertRejectedByEngine(
                engine.Execute(PlayerColor.White, new ResignCommand()),
                CommandRejection.GameOver
            );
        }

        [Test]
        public void TimeOut_AfterGameOver_IsGameOver()
        {
            var engine = BeginEngine(Over());

            AssertRejectedByEngine(engine.TimeOut(DecisionId), CommandRejection.GameOver);
        }

        [Test]
        public void Abort_AfterGameOver_IsGameOver()
        {
            var engine = BeginEngine(Over());

            AssertRejectedByEngine(
                engine.Abort(GameOverReason.Abandoned),
                CommandRejection.GameOver
            );
        }

        [Test]
        public void Execute_WhileStalled_IsStalled()
        {
            var engine = BeginEngine(Stalled());

            AssertRejectedByEngine(
                engine.Execute(PlayerColor.Black, new EndTurnCommand()),
                CommandRejection.Stalled
            );
        }

        [Test]
        public void TimeOut_WhileStalled_IsStalled()
        {
            var engine = BeginEngine(Stalled());

            AssertRejectedByEngine(engine.TimeOut(DecisionId), CommandRejection.Stalled);
        }

        [Test]
        public void TimeOut_OfAnotherDecision_IsStaleDecision()
        {
            var engine = BlackAwaitingMove();

            AssertRejectedByEngine(engine.TimeOut(DecisionId - 1), CommandRejection.StaleDecision);
        }

        /// <summary>
        /// Neither the player to move nor the waiting player can promote when no pawn awaits it.
        /// </summary>
        [TestCase(PlayerColor.Black, BlackPawnE)]
        [TestCase(PlayerColor.White, WhitePawnE)]
        public void Promote_WithNoPawnWaiting_IsNoPromotionPending(PlayerColor player, int pawnId)
        {
            var engine = BlackAwaitingMove();

            AssertRejectedByEngine(
                engine.Execute(player, new PromoteCommand(pawnId, PieceType.Queen)),
                CommandRejection.NoPromotionPending
            );
        }

        [Test]
        public void ActionWhilePawnAwaitsPromotion_IsAwaitingPromotion()
        {
            var engine = BlackPawnAwaitingPromotion();

            AssertRejectedByEngine(
                engine.Execute(PlayerColor.Black, new MoveCommand(BlackPawnE, Sq("e5"))),
                CommandRejection.AwaitingPromotion
            );
        }

        [Test]
        public void PromoteByPlayerOnTurn_ForOpponentsPawn_IsNotYourDecision()
        {
            var engine = BeginEngine(
                AwaitingPromotion(PlayerColor.White, PlayerColor.Black, WhitePawnE)
            );

            AssertRejectedByEngine(
                engine.Execute(PlayerColor.White, new PromoteCommand(WhitePawnE, PieceType.Rook)),
                CommandRejection.NotYourDecision
            );
        }

        [Test]
        public void Promote_OfAnotherPawn_IsNoPromotionPending()
        {
            var engine = BlackPawnAwaitingPromotion();

            AssertRejectedByEngine(
                engine.Execute(PlayerColor.Black, new PromoteCommand(BlackPawnE, PieceType.Queen)),
                CommandRejection.NoPromotionPending
            );
        }

        [TestCase(PieceType.King)]
        [TestCase(PieceType.Pawn)]
        public void Promote_ToNonPromotionType_IsInvalidPromotionType(PieceType type)
        {
            var engine = BlackPawnAwaitingPromotion();

            AssertRejectedByEngine(
                engine.Execute(PlayerColor.Black, new PromoteCommand(BlackPawnA, type)),
                CommandRejection.InvalidPromotionType
            );
        }

        [Test]
        public void Execute_ByWaitingPlayer_IsNotYourTurn()
        {
            var engine = BlackAwaitingMove();

            AssertRejectedByEngine(
                engine.Execute(PlayerColor.White, new MoveCommand(WhitePawnE, Sq("e4"))),
                CommandRejection.NotYourTurn
            );
        }

        [Test]
        public void Execute_UnsupportedCommand_IsUnknownCommand()
        {
            var engine = BlackAwaitingMove();

            AssertRejectedByEngine(
                engine.Execute(PlayerColor.Black, new UnsupportedCommand()),
                CommandRejection.UnknownCommand
            );
        }

        [Test]
        public void ActionRejectedByProcessor_IsPassedThrough_WithoutContinuingTheTurn()
        {
            var engine = BlackAwaitingMove();
            var move = new MoveCommand(BlackPawnE, Sq("e4"));
            _actions.Move(move).Returns(CommandRejection.IllegalMove);

            var result = engine.Execute(PlayerColor.Black, move);

            Assert.That(result.Rejection, Is.EqualTo(CommandRejection.IllegalMove));
            Assert.That(result.Events, Is.Empty);
            _turns.DidNotReceive().ContinueAfterAction();
        }

        [Test]
        public void EndTurnRejectedByProcessor_IsPassedThrough()
        {
            var engine = BlackAwaitingMove();
            _turns.EndTurnByCommand().Returns(CommandRejection.BudgetNotSpent);

            var result = engine.Execute(PlayerColor.Black, new EndTurnCommand());

            Assert.That(result.Rejection, Is.EqualTo(CommandRejection.BudgetNotSpent));
            Assert.That(_actions.ReceivedCalls(), Is.Empty);
        }
    }
}
