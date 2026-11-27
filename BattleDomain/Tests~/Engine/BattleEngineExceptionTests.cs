using System;
using System.Collections.Generic;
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
    /// Covers the programming or data errors it raises as exceptions, and which of them fault the engine.
    /// </summary>
    [TestFixture]
    [Category(TestCategory.Exception)]
    public sealed class BattleEngineExceptionTests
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

        private static readonly MoveCommand AnyMove = new MoveCommand(BlackPawnE, Sq("e5"));

        private BattleEngine BlackAwaitingMove() =>
            BeginEngine(Awaiting(PlayerColor.Black, BudgetKind.Move));

        /// <summary>
        /// The call throws before it touches the match, so the engine keeps running.
        /// </summary>
        private static void AssertThrowsWithoutFaulting<TException>(
            BattleEngine engine,
            TestDelegate call
        )
            where TException : Exception
        {
            Assert.Throws<TException>(call);
            Assert.That(engine.IsOver, Is.False);
            Assert.That(engine.IsFaulted, Is.False);
        }

        [Test]
        public void Create_InvalidRuleSet_ThrowsBeforeMakingTheDeck()
        {
            var rules = DefaultRuleSets
                .UnoChessDraw()
                .WithConstraints(c => c with { HomeRanks = ConstraintSpec.MinHomeRanks - 1 });
            var ex = Assert.Throws<ArgumentException>(() => BattleEngine.Create(rules, _factory));
            Assert.That(ex.Message, Does.Contain("HomeRanks"));
            _factory.DidNotReceiveWithAnyArgs().Create(default);
        }

        [Test]
        public void Create_FactoryReturningNoDeck_Throws()
        {
            _factory.Create(Arg.Any<DeckSpec>()).Returns((IDeckSource)null);

            var ex = Assert.Throws<InvalidOperationException>(() =>
                BattleEngine.Create(DefaultRuleSets.UnoChessDraw(), _factory)
            );
            Assert.That(ex.Message, Does.Contain("no deck"));
        }

        [Test]
        public void Create_NullRules_Throws()
        {
            Assert.Throws<ArgumentNullException>(() =>
                BattleEngine.Create(null, new DeckFactory(seed: 1))
            );
        }

        [Test]
        public void Create_NullDeckFactory_Throws()
        {
            Assert.Throws<ArgumentNullException>(() =>
                BattleEngine.Create(DefaultRuleSets.UnoChessDraw(), null)
            );
        }

        [Test]
        public void FailResult_WithoutReason_Throws()
        {
            Assert.Throws<ArgumentException>(() => EngineResult.Fail(CommandRejection.None));
        }

        [Test]
        public void Begin_Twice_ThrowsAndFaults()
        {
            var engine = BlackAwaitingMove();
            var seqBefore = engine.LastSeq;

            var ex = Assert.Throws<InvalidOperationException>(() => engine.Begin());

            Assert.That(ex.Message, Does.Contain("already begun"));
            Assert.That(engine.IsFaulted, Is.True);
            Assert.That(engine.LastSeq, Is.EqualTo(seqBefore));
            _turns.DidNotReceive().RunTurnsFrom(Arg.Any<PlayerColor>());
        }

        private static IEnumerable<TestCaseData> CallsBeforeBegin()
        {
            yield return new TestCaseData(
                (Action<BattleEngine>)(e => e.Execute(PlayerColor.Black, new ResignCommand()))
            ).SetArgDisplayNames("Execute");
            yield return new TestCaseData(
                (Action<BattleEngine>)(e => e.TimeOut(DecisionId))
            ).SetArgDisplayNames("TimeOut");
            yield return new TestCaseData(
                (Action<BattleEngine>)(e => e.Abort(GameOverReason.Abandoned))
            ).SetArgDisplayNames("Abort Abandoned");
            yield return new TestCaseData(
                (Action<BattleEngine>)(e => e.Abort(GameOverReason.Stalled))
            ).SetArgDisplayNames("Abort Stalled");
        }

        [TestCaseSource(nameof(CallsBeforeBegin))]
        public void CallBeforeBegin_ThrowsAndFaults(Action<BattleEngine> call)
        {
            var engine = CreateEngine(NotBegun());

            var ex = Assert.Throws<InvalidOperationException>(() => call(engine));

            Assert.That(ex.Message, Does.Contain("Begin first"));
            Assert.That(engine.IsFaulted, Is.True);
            Assert.That(HasNoProcessorCalls, Is.True);
        }

        [Test]
        public void ProcessorFailure_Propagates_DropsItsEventsAndFaults()
        {
            var session = Awaiting(PlayerColor.Black, BudgetKind.Move);
            var engine = BeginEngine(session);
            var seqBefore = engine.LastSeq;
            _actions
                .Move(AnyMove)
                .Returns(_ =>
                {
                    EmitEvent(session);
                    throw new InvalidOperationException("deck offline");
                });

            var ex = Assert.Throws<InvalidOperationException>(() =>
                engine.Execute(PlayerColor.Black, AnyMove)
            );

            Assert.That(ex.Message, Is.EqualTo("deck offline"));
            Assert.That(engine.IsFaulted, Is.True);
            Assert.That(engine.LastSeq, Is.EqualTo(seqBefore));
            Assert.DoesNotThrow(() => session.Events.RequireEmpty());
        }

        /// <summary>
        /// A rejected action must change nothing; events left behind mean the processor broke that rule.
        /// </summary>
        [Test]
        public void RejectionThatLeftEvents_ThrowsAndFaults()
        {
            var session = Awaiting(PlayerColor.Black, BudgetKind.Move);
            var engine = BeginEngine(session);
            _actions
                .Move(AnyMove)
                .Returns(_ =>
                {
                    EmitEvent(session);
                    return CommandRejection.IllegalMove;
                });

            var ex = Assert.Throws<InvalidOperationException>(() =>
                engine.Execute(PlayerColor.Black, AnyMove)
            );

            Assert.That(ex.Message, Does.Contain("no call committed"));
            Assert.That(engine.IsFaulted, Is.True);
        }

        [Test]
        public void CallAfterFault_Throws()
        {
            var engine = BlackAwaitingMove();
            _actions
                .Move(AnyMove)
                .Returns(_ => throw new InvalidOperationException("deck offline"));
            Assert.Throws<InvalidOperationException>(() =>
                engine.Execute(PlayerColor.Black, AnyMove)
            );
            _turns.ClearReceivedCalls();

            var ex = Assert.Throws<InvalidOperationException>(() => engine.TimeOut(DecisionId));

            Assert.That(ex.Message, Does.Contain("faulted"));
            Assert.That(_turns.ReceivedCalls(), Is.Empty);
        }

        [TestCase((PlayerColor)99)]
        [TestCase(PlayerColor.None)]
        public void Execute_ByPlayerNotASide_ThrowsWithoutFaulting(PlayerColor player)
        {
            var engine = BlackAwaitingMove();

            AssertThrowsWithoutFaulting<ArgumentOutOfRangeException>(engine, () =>
                engine.Execute(player, new ResignCommand())
            );
        }

        [Test]
        public void Abort_WithUndefinedReason_ThrowsWithoutFaulting()
        {
            var engine = BlackAwaitingMove();

            AssertThrowsWithoutFaulting<ArgumentOutOfRangeException>(engine, () =>
                engine.Abort((GameOverReason)99)
            );
        }

        [TestCase(GameOverReason.KingCaptured)]
        [TestCase(GameOverReason.Resign)]
        public void Abort_WithReasonThatDecidesWinner_ThrowsWithoutFaulting(GameOverReason reason)
        {
            var engine = BlackAwaitingMove();

            AssertThrowsWithoutFaulting<ArgumentException>(engine, () => engine.Abort(reason));
        }

        [Test]
        public void Abort_ForStalledWhileNotStalled_ThrowsWithoutFaulting()
        {
            var engine = BlackAwaitingMove();

            AssertThrowsWithoutFaulting<InvalidOperationException>(engine, () =>
                engine.Abort(GameOverReason.Stalled)
            );
        }
    }
}
