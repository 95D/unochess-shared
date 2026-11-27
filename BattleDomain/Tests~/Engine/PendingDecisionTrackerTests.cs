using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using NSubstitute;
using NUnit.Framework;
using UnoChessShared.BattleDomain.Command;
using UnoChessShared.BattleDomain.Deck;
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
    /// A unit test for <see cref="PendingDecisionTracker"/>.
    /// Follows a match through its events and checks the tracker against the engine after every call.
    /// </summary>
    [TestFixture]
    [Category(TestCategory.Success)]
    public sealed class PendingDecisionTrackerTests
    {
        private IDeckSource _deck;
        private IDeckFactory _factory;

        [SetUp]
        public void SetUp()
        {
            _deck = Substitute.For<IDeckSource>();
            _factory = Substitute.For<IDeckFactory>();
            _factory.Create(Arg.Any<DeckSpec>()).Returns(_deck);
        }

        /// <summary>
        /// Creates a real engine over the deck mock and begins it; returns the engine and the events of its start.
        /// </summary>
        private (BattleEngine Engine, ImmutableArray<GameEvent> Events) Begin(RuleSet rules = null)
        {
            var engine = BattleEngine.Create(rules ?? DefaultRuleSets.UnoChessDraw(), _factory);
            return (engine, engine.Begin().Events);
        }

        /// <summary>
        /// Applies events to tracker, checks that it follows the engine, and returns the tracker that follows them.
        /// </summary>
        private static PendingDecisionTracker AssertFollows(
            BattleEngine engine,
            IEnumerable<GameEvent> events,
            PendingDecisionTracker tracker
        )
        {
            var next = events.Aggregate(tracker, (t, e) => t.Apply(e));
            Assert.That(next.Current, Is.EqualTo(engine.PendingDecision));
            return next;
        }

        [Test]
        public void PromotionWithBudgetLeft_IsFollowed()
        {
            var tracker = new PendingDecisionTracker();
            _deck.Draw().Returns(Card.CreateNumber(6), Card.CreateNumber(1), Card.CreateNumber(1));
            var (engine, start) = Begin(
                DefaultRuleSets
                    .UnoChessDraw()
                    .WithCardEffects(CardKeys.ForKind(CardKind.Number), e =>
                        e.SetItem(0, e[0] with { IsUniquePerPiece = false })
                    )
            );
            tracker = AssertFollows(engine, start, tracker);

            foreach (var to in new[] { "a5", "a4", "a3", "b2", "a1" })
                tracker = AssertFollows(
                    engine,
                    engine.Execute(PlayerColor.Black, new MoveCommand(BlackPawnA, Sq(to))).Events,
                    tracker
                );
            Assert.That(tracker.Current.Kind, Is.EqualTo(DecisionKind.Promotion));

            tracker = AssertFollows(
                engine,
                engine
                    .Execute(PlayerColor.Black, new PromoteCommand(BlackPawnA, PieceType.Rook))
                    .Events,
                tracker
            );
            Assert.That(tracker.Current.Kind, Is.EqualTo(DecisionKind.Action));

            tracker = AssertFollows(
                engine,
                engine.TimeOut(engine.PendingDecision.Id).Events,
                tracker
            );
        }

        [Test]
        public void OpponentsPromotionDuringSwap_IsFollowed()
        {
            var tracker = new PendingDecisionTracker();
            _deck
                .Draw()
                .Returns(
                    Card.CreateNumber(4),
                    Card.CreateWild(),
                    Card.CreateNumber(1),
                    Card.CreateNumber(1)
                );
            var (engine, start) = Begin(
                DefaultRuleSets
                    .UnoChessDraw()
                    .WithCardEffects(CardKeys.ForKind(CardKind.Number), e =>
                        e.SetItem(0, e[0] with { IsUniquePerPiece = false })
                    )
            );
            tracker = AssertFollows(engine, start, tracker);
            foreach (var to in new[] { "c6", "b4", "c2", "a1" })
                tracker = AssertFollows(
                    engine,
                    engine.Execute(PlayerColor.Black, new MoveCommand(BlackKnightB, Sq(to))).Events,
                    tracker
                );

            tracker = AssertFollows(
                engine,
                engine.Execute(PlayerColor.White, new SwapCommand(WhitePawnE, BlackKnightB)).Events,
                tracker
            );
            Assert.That(tracker.Current.Player, Is.EqualTo(PlayerColor.Black));

            tracker = AssertFollows(
                engine,
                engine
                    .Execute(PlayerColor.Black, new PromoteCommand(WhitePawnE, PieceType.Queen))
                    .Events,
                tracker
            );
        }

        [Test]
        public void Apply_LeavesTheTrackerAsItWas()
        {
            var tracker = new PendingDecisionTracker();

            var next = tracker.Apply(
                new BudgetGrantedEvent(
                    2,
                    1,
                    PlayerColor.White,
                    BudgetKind.Move,
                    1,
                    true,
                    false,
                    EnPassantInfo.None
                )
            );

            Assert.That(tracker.Current, Is.Null);
            Assert.That(next.Current, Is.EqualTo(PendingDecision.ForAction(2, PlayerColor.White)));
        }

        [Test]
        public void GameOver_ClearsTheDecision()
        {
            var tracker = new PendingDecisionTracker();
            _deck.Draw().Returns(Card.CreateNumber(1), Card.CreateNumber(1));
            var (engine, start) = Begin();
            tracker = AssertFollows(engine, start, tracker);

            tracker = AssertFollows(
                engine,
                engine.Execute(PlayerColor.White, new ResignCommand()).Events,
                tracker
            );
            Assert.That(tracker.Current, Is.Null);
        }
    }
}
