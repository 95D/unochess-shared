using System;
using System.Linq;
using NSubstitute;
using NUnit.Framework;
using UnoChessShared.BattleDomain.Command;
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
    /// A unit test for <see cref="BattleEngine"/> with mocked processors.
    /// Covers which processor an accepted call runs, in which order, and the events it commits.
    /// </summary>
    [TestFixture]
    [Category(TestCategory.Success)]
    public sealed class BattleEngineSuccessTests
    {
        private const long DecisionId = 4;

        private IDeckSource _deck;
        private ITurnProcessor _turns;
        private IActionProcessor _actions;
        private IDeckFactory _factory;

        [SetUp]
        public void SetUp()
        {
            _deck = Substitute.For<IDeckSource>();
            _turns = Substitute.For<ITurnProcessor>();
            _actions = Substitute.For<IActionProcessor>();
            _factory = Substitute.For<IDeckFactory>();
            _factory.Create(Arg.Any<DeckSpec>()).Returns(_deck);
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
        /// Emits a stand-in event the way a processor would; returns its Seq.
        /// </summary>
        private static long EmitEvent(BattleSession session) =>
            session.Events.Emit(seq => new TurnStartedEvent(seq, 1, PlayerColor.Black));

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

        private static readonly MoveCommand AnyMove = new MoveCommand(BlackPawnE, Sq("e5"));

        private BattleEngine BlackAwaitingMove() =>
            BeginEngine(Awaiting(PlayerColor.Black, BudgetKind.Move));

        [Test]
        public void Create_HasTheFactoryDealTheRulesDeck_WithoutBeginning()
        {
            var rules = DefaultRuleSets.UnoChessDraw();
            var engine = BattleEngine.Create(rules, _factory);

            _factory.Received(1).Create(rules.Deck);
            Assert.That(engine.IsStarted, Is.False);
            Assert.That(engine.LastSeq, Is.EqualTo(0));
        }

        [Test]
        public void Begin_AnnouncesTheMatch_ThenRunsTurnsFromFirstPlayer()
        {
            var rules = DefaultRuleSets
                .UnoChessDraw()
                .WithConstraints(c => c with { HomeRanks = 3 });
            _deck.TotalCount.Returns(40);
            var session = new BattleSession(rules, _deck);
            var engine = CreateEngine(session);
            _turns.When(t => t.RunTurnsFrom(Arg.Any<PlayerColor>())).Do(_ => EmitEvent(session));

            var result = engine.Begin();

            Assert.That(result.IsSuccess, Is.True);
            Assert.That(engine.IsStarted, Is.True);
            _turns.Received(1).RunTurnsFrom(rules.FirstPlayer);
            Assert.That(
                result.Events.Select(e => e.GetType()),
                Is.EqualTo(new[] { typeof(GameStartedEvent), typeof(TurnStartedEvent) })
            );
            var started = (GameStartedEvent)result.Events[0];
            Assert.That(started.DeckCount, Is.EqualTo(40));
            Assert.That(started.Constraints, Is.EqualTo(rules.Constraints));
            Assert.That(started.Pieces, Is.EqualTo(engine.Board.BoardPieces));
            Assert.That(engine.LastSeq, Is.EqualTo(result.Events.Last().Seq));
        }

        /// <summary>
        /// The action runs on the action processor, and only then does the turn processor continue the turn.
        /// </summary>
        private void AssertAppliesThenContinues(
            BattleCommand command,
            Func<IActionProcessor, CommandRejection> action
        )
        {
            var engine = BlackAwaitingMove();
            action(_actions).Returns(CommandRejection.None);

            var result = engine.Execute(PlayerColor.Black, command);

            Assert.That(result.IsSuccess, Is.True);
            Received.InOrder(() =>
            {
                action(_actions);
                _turns.ContinueAfterAction();
            });
        }

        [Test]
        public void Execute_Move_AppliesItThenContinuesTheTurn()
        {
            AssertAppliesThenContinues(AnyMove, a => a.Move(AnyMove));
        }

        [Test]
        public void Execute_Summon_AppliesItThenContinuesTheTurn()
        {
            var summon = new SummonCommand(PieceType.Pawn, Sq("e6"));
            AssertAppliesThenContinues(summon, a => a.Summon(summon));
        }

        [Test]
        public void Execute_Swap_AppliesItThenContinuesTheTurn()
        {
            var swap = new SwapCommand(BlackKnightB, WhiteBishopC);
            AssertAppliesThenContinues(swap, a => a.Swap(swap));
        }

        [Test]
        public void Execute_CommitsTheEventsTheProcessorsEmitInOrder()
        {
            var session = Awaiting(PlayerColor.Black, BudgetKind.Move);
            var engine = BeginEngine(session);
            var seqBefore = engine.LastSeq;
            _actions
                .Move(AnyMove)
                .Returns(_ =>
                {
                    EmitEvent(session);
                    return CommandRejection.None;
                });
            _turns.When(t => t.ContinueAfterAction()).Do(_ => EmitEvent(session));

            var result = engine.Execute(PlayerColor.Black, AnyMove);

            Assert.That(
                result.Events.Select(e => e.Seq),
                Is.EqualTo(new[] { seqBefore + 1, seqBefore + 2 })
            );
            Assert.That(engine.LastSeq, Is.EqualTo(seqBefore + 2));
        }

        [Test]
        public void Execute_EndTurn_GoesToTheTurnProcessorOnly()
        {
            var engine = BlackAwaitingMove();
            _turns.EndTurnByCommand().Returns(CommandRejection.None);

            var result = engine.Execute(PlayerColor.Black, new EndTurnCommand());

            Assert.That(result.IsSuccess, Is.True);
            _turns.Received(1).EndTurnByCommand();
            _turns.DidNotReceive().ContinueAfterAction();
            Assert.That(_actions.ReceivedCalls(), Is.Empty);
        }

        /// <summary>
        /// Either player may resign at any time, the player to move or the waiting one.
        /// </summary>
        [TestCase(PlayerColor.Black, PlayerColor.White)]
        [TestCase(PlayerColor.White, PlayerColor.Black)]
        public void Resign_EndsGameWithOpponentAsWinner(PlayerColor resigner, PlayerColor winner)
        {
            var engine = BlackAwaitingMove();

            var result = engine.Execute(resigner, new ResignCommand());

            Assert.That(engine.IsOver, Is.True);
            Assert.That(engine.Winner, Is.EqualTo(winner));
            Assert.That(engine.Turn.Phase, Is.EqualTo(TurnPhase.Ended));
            Assert.That(
                result.Events.OfType<GameOverEvent>().Single().Reason,
                Is.EqualTo(GameOverReason.Resign)
            );
            Assert.That(HasNoProcessorCalls, Is.True);
        }

        [Test]
        public void Resign_WhileStalled_EndsGame()
        {
            var engine = BeginEngine(Stalled());

            var result = engine.Execute(PlayerColor.Black, new ResignCommand());

            Assert.That(result.IsSuccess, Is.True);
            Assert.That(engine.Winner, Is.EqualTo(PlayerColor.White));
        }

        /// <summary>
        /// The owner of the waiting pawn chooses, even during the opponent's turn.
        /// </summary>
        [Test]
        public void Promote_ByOwnerOfWaitingPawn_PromotesThenContinuesTheTurn()
        {
            var engine = BeginEngine(
                AwaitingPromotion(PlayerColor.White, PlayerColor.Black, WhitePawnE)
            );

            var result = engine.Execute(
                PlayerColor.Black,
                new PromoteCommand(WhitePawnE, PieceType.Rook)
            );

            Assert.That(result.IsSuccess, Is.True);
            Received.InOrder(() =>
            {
                _actions.Promote(PieceType.Rook);
                _turns.ContinueAfterAction();
            });
        }

        [Test]
        public void TimeOut_OfActionDecision_EndsTurnByTimeout()
        {
            var engine = BlackAwaitingMove();

            var result = engine.TimeOut(DecisionId);

            Assert.That(result.IsSuccess, Is.True);
            _turns.Received(1).EndTurnAndContinue(TurnEndReason.Timeout);
            Assert.That(_actions.ReceivedCalls(), Is.Empty);
        }

        [Test]
        public void TimeOut_OfPromotionDecision_PromotesToQueenThenContinuesTheTurn()
        {
            var engine = BeginEngine(
                AwaitingPromotion(PlayerColor.Black, PlayerColor.Black, BlackPawnA)
            );

            var result = engine.TimeOut(DecisionId);

            Assert.That(result.IsSuccess, Is.True);
            Received.InOrder(() =>
            {
                _actions.Promote(PieceType.Queen);
                _turns.ContinueAfterAction();
            });
        }

        [Test]
        public void Abort_EndsMatchInDraw()
        {
            var engine = BlackAwaitingMove();

            var result = engine.Abort(GameOverReason.Abandoned);

            var over = result.Events.OfType<GameOverEvent>().Single();
            Assert.That(over.Winner, Is.EqualTo(PlayerColor.None));
            Assert.That(over.Reason, Is.EqualTo(GameOverReason.Abandoned));
            Assert.That(engine.IsDraw, Is.True);
            Assert.That(engine.PendingDecision, Is.Null);
            Assert.That(HasNoProcessorCalls, Is.True);
        }

        [Test]
        public void Abort_OfStalledMatch_EndsInDraw()
        {
            var engine = BeginEngine(Stalled());

            var result = engine.Abort(GameOverReason.Stalled);

            Assert.That(result.IsSuccess, Is.True);
            Assert.That(engine.IsDraw, Is.True);
        }

        [Test]
        public void BeforeBegin_QueriesAnswerWithoutATurn()
        {
            var engine = CreateEngine(NotBegun());

            Assert.That(engine.IsStarted, Is.False);
            Assert.That(engine.Turn, Is.Null);
            Assert.That(engine.PendingDecision, Is.Null);
            Assert.That(engine.GetLegalMoves(BlackPawnE), Is.Empty);
            Assert.That(engine.HasAnyLegalAction(), Is.False);
            Assert.That(engine.TurnLogs, Is.Empty);
        }

        [Test]
        public void GetLegalMoves_WhileMoveIsAwaited_ListsThePieceMoves()
        {
            var engine = BlackAwaitingMove();

            Assert.That(
                engine.GetLegalMoves(BlackPawnE).Select(m => m.To),
                Is.EquivalentTo(new[] { Sq("e6"), Sq("e5") })
            );
            Assert.That(engine.HasAnyLegalAction(), Is.True);
        }

        [Test]
        public void GetLegalMoves_UnderAnotherBudget_IsEmpty()
        {
            var engine = BeginEngine(Awaiting(PlayerColor.Black, BudgetKind.Swap));

            Assert.That(engine.GetLegalMoves(BlackPawnE), Is.Empty);
        }

        [Test]
        public void AfterGameOver_NoMoveOrActionIsLegal()
        {
            var engine = BeginEngine(Over());

            Assert.That(engine.GetLegalMoves(BlackPawnE), Is.Empty);
            Assert.That(engine.HasAnyLegalAction(), Is.False);
        }
    }
}
