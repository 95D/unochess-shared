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
    /// An integration test for <see cref="BattleEngine"/> with its real processors.
    /// Covers the hand-offs the turn and action processors make only through the shared session.
    /// </summary>
    [TestFixture]
    [Category(TestCategory.Success)]
    public sealed class BattleEngineIntegrationTests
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
        /// Begun; Black awaits the given number of moves. Later cards feed the following turns.
        /// </summary>
        private BattleEngine BlackToMove(int moves = 1)
        {
            _deck
                .Draw()
                .Returns(Card.CreateNumber(moves), Card.CreateNumber(1), Card.CreateNumber(1));
            return Begin().Engine;
        }

        /// <summary>
        /// Black spends Number 5 on a7-a5, a5-a4, a4-a3, a3xb2 and b2xa1; its a-pawn now awaits Black's promotion choice.
        /// White draws the given card next (Number 1 by default). A budget above 5 leaves Black actions after the promotion.
        /// </summary>
        private BattleEngine BlackPawnAwaitingPromotion(Card whitesCard = null, int budget = 5)
        {
            var rules = DefaultRuleSets
                .UnoChessDraw()
                .WithCardEffects(CardKeys.ForKind(CardKind.Number), e =>
                    e.SetItem(0, e[0] with { IsUniquePerPiece = false })
                );
            _deck
                .Draw()
                .Returns(
                    Card.CreateNumber(budget),
                    whitesCard ?? Card.CreateNumber(1),
                    Card.CreateNumber(1)
                );
            var engine = Begin(rules).Engine;
            foreach (var to in new[] { "a5", "a4", "a3", "b2", "a1" })
                engine.Execute(PlayerColor.Black, new MoveCommand(BlackPawnA, Sq(to)));
            return engine;
        }

        /// <summary>
        /// Black's knight takes c2 and a1 with Number 4; White then swaps its e-pawn with that knight (Wild),
        /// which leaves a Black pawn on a1, Black's promotion rank, during White's turn.
        /// </summary>
        private (BattleEngine Engine, EngineResult Swap) WhiteSwapLeavingBlackPawnOnA1()
        {
            var rules = DefaultRuleSets
                .UnoChessDraw()
                .WithCardEffects(CardKeys.ForKind(CardKind.Number), e =>
                    e.SetItem(0, e[0] with { IsUniquePerPiece = false })
                );
            _deck
                .Draw()
                .Returns(
                    Card.CreateNumber(4),
                    Card.CreateWild(),
                    Card.CreateNumber(1),
                    Card.CreateNumber(1)
                );
            var engine = Begin(rules).Engine;
            foreach (var to in new[] { "c6", "b4", "c2", "a1" })
                engine.Execute(PlayerColor.Black, new MoveCommand(BlackKnightB, Sq(to)));
            var swap = engine.Execute(PlayerColor.White, new SwapCommand(WhitePawnE, BlackKnightB));
            return (engine, swap);
        }

        /// <summary>
        /// Begun with only summon cards while both home zones are full, so no turn ever awaits a command.
        /// </summary>
        private BattleEngine Stalled()
        {
            _deck.Draw().Returns(Card.CreateDraw2());
            return Begin().Engine;
        }

        [Test]
        public void Begin_DrawsForFirstPlayerAndAwaitsAction()
        {
            _deck.Draw().Returns(Card.CreateNumber(1));

            var (engine, events) = Begin();

            Assert.That(
                events.Select(e => e.GetType()).ToArray(),
                Is.EqualTo(
                    new[]
                    {
                        typeof(GameStartedEvent),
                        typeof(TurnStartedEvent),
                        typeof(CardDrawnEvent),
                        typeof(BudgetGrantedEvent),
                    }
                )
            );
            Assert.That(engine.Turn.Player, Is.EqualTo(PlayerColor.Black));
            Assert.That(engine.Turn.Phase, Is.EqualTo(TurnPhase.AwaitAction));
            Assert.That(
                engine.PendingDecision.Id,
                Is.EqualTo(events.OfType<BudgetGrantedEvent>().Single().Seq)
            );
            Assert.That(engine.LastSeq, Is.EqualTo(events.Last().Seq));
        }

        [Test]
        public void Begin_WithSameSeed_ReproducesTheMatchDraws()
        {
            var rules = DefaultRuleSets.UnoChessDraw();

            var first = DrawsOfTimedOutMatch(rules, seed: 7);
            var second = DrawsOfTimedOutMatch(rules, seed: 7);

            Assert.That(first.Count, Is.GreaterThan(rules.Deck.Cards.Sum(e => e.Count)));
            Assert.That(second, Is.EqualTo(first));
        }

        /// <summary>
        /// The cards a match draws when every decision times out, for more turns than the deck has cards.
        /// </summary>
        private static List<Card> DrawsOfTimedOutMatch(RuleSet rules, int seed)
        {
            const int Decisions = 150;
            var engine = BattleEngine.Create(rules, new DeckFactory(seed));
            var draws = engine.Begin().Events.OfType<CardDrawnEvent>().Select(e => e.Card).ToList();
            for (var i = 0; i < Decisions && engine.PendingDecision != null; i++)
                draws.AddRange(
                    engine
                        .TimeOut(engine.PendingDecision.Id)
                        .Events.OfType<CardDrawnEvent>()
                        .Select(e => e.Card)
                );
            return draws;
        }

        [Test]
        public void Move_ExhaustingBudget_PassesTurnToOpponent()
        {
            var engine = BlackToMove();

            var result = engine.Execute(PlayerColor.Black, new MoveCommand(BlackPawnE, Sq("e5")));

            Assert.That(
                result.Events.Select(e => e.GetType()).ToArray(),
                Is.EqualTo(
                    new[]
                    {
                        typeof(ActionAppliedEvent),
                        typeof(TurnEndedEvent),
                        typeof(TurnStartedEvent),
                        typeof(CardDrawnEvent),
                        typeof(BudgetGrantedEvent),
                    }
                )
            );
            Assert.That(
                result.Events.OfType<TurnEndedEvent>().Single().Reason,
                Is.EqualTo(TurnEndReason.BudgetExhausted)
            );
            Assert.That(engine.Turn.Player, Is.EqualTo(PlayerColor.White));
        }

        /// <summary>
        /// Black moves a pawn, then every following turn draws Reverse: each one inverts only the previous turn's ops,
        /// so the pawn alternates between its start square and its destination however long the chain is.
        /// </summary>
        [TestCase(1, "e7")]
        [TestCase(2, "e5")]
        [TestCase(3, "e7")]
        public void ReverseChain_AlternatesTheBoard(int reverseCount, string expectedSquare)
        {
            var laterCards = Enumerable
                .Range(0, reverseCount)
                .Select(_ => Card.CreateReverse())
                .Append(Card.CreateNumber(1))
                .ToArray();
            _deck.Draw().Returns(Card.CreateNumber(1), laterCards);
            var engine = Begin().Engine;

            var result = engine.Execute(PlayerColor.Black, new MoveCommand(BlackPawnE, Sq("e5")));

            Assert.That(
                result.Events.OfType<CardRevertedEvent>().Count(),
                Is.EqualTo(reverseCount)
            );
            Assert.That(engine.Board.GetById(BlackPawnE).Square, Is.EqualTo(Sq(expectedSquare)));
            Assert.That(engine.Turn.Phase, Is.EqualTo(TurnPhase.AwaitAction));
        }

        [Test]
        public void MoveToPromotionRank_WaitsForOwnersChoice_ThenPromotesAndEndsTurn()
        {
            var engine = BlackPawnAwaitingPromotion();

            Assert.That(engine.Turn.Phase, Is.EqualTo(TurnPhase.AwaitPromotion));
            Assert.That(
                engine.PendingDecision,
                Is.EqualTo(
                    PendingDecision.ForPromotion(engine.LastSeq, PlayerColor.Black, BlackPawnA)
                )
            );

            var result = engine.Execute(
                PlayerColor.Black,
                new PromoteCommand(BlackPawnA, PieceType.Knight)
            );

            Assert.That(engine.Board.GetById(BlackPawnA).Type, Is.EqualTo(PieceType.Knight));
            Assert.That(
                result.Events.OfType<TurnEndedEvent>().Single().Reason,
                Is.EqualTo(TurnEndReason.BudgetExhausted)
            );
            Assert.That(engine.Turn.Player, Is.EqualTo(PlayerColor.White));
        }

        [Test]
        public void TimeOut_OfPromotionDecision_PromotesToQueenAndEndsTurn()
        {
            var engine = BlackPawnAwaitingPromotion();

            var result = engine.TimeOut(engine.PendingDecision.Id);

            Assert.That(engine.Board.GetById(BlackPawnA).Type, Is.EqualTo(PieceType.Queen));
            Assert.That(
                result.Events.OfType<TurnEndedEvent>().Single().Reason,
                Is.EqualTo(TurnEndReason.BudgetExhausted)
            );
        }

        /// <summary>
        /// With budget left, the action wait reopens under the promotion's ActionApplied Seq, so a timer of an earlier wait stays stale.
        /// </summary>
        [Test]
        public void PromotionWithBudgetLeft_ReopensActionWaitUnderNewId()
        {
            var engine = BlackPawnAwaitingPromotion(budget: 6);
            var promotionDecisionId = engine.PendingDecision.Id;

            var result = engine.Execute(
                PlayerColor.Black,
                new PromoteCommand(BlackPawnA, PieceType.Rook)
            );

            var promotionSeq = result.Events.OfType<ActionAppliedEvent>().Single().Seq;
            Assert.That(engine.PendingDecision.Kind, Is.EqualTo(DecisionKind.Action));
            Assert.That(engine.PendingDecision.Id, Is.EqualTo(promotionSeq));
            Assert.That(
                engine.TimeOut(promotionDecisionId).Rejection,
                Is.EqualTo(CommandRejection.StaleDecision)
            );
        }

        /// <summary>
        /// The moves and the promotion all belong to Black's card, so White's Reverse undoes them together.
        /// </summary>
        [Test]
        public void ReverseAfterPromotion_UndoesMovesAndPromotion()
        {
            var startPieces = BoardState.CreateStandard().BoardPieces.ToList();
            var engine = BlackPawnAwaitingPromotion(Card.CreateReverse());

            var result = engine.Execute(
                PlayerColor.Black,
                new PromoteCommand(BlackPawnA, PieceType.Queen)
            );

            Assert.That(
                result.Events.OfType<CardRevertedEvent>().Single().Direction,
                Is.EqualTo(RevertDirection.Rewind)
            );
            Assert.That(engine.Board.BoardPieces, Is.EqualTo(startPieces));
        }

        /// <summary>
        /// A swap can leave the opponent's pawn on its promotion rank; the opponent chooses during the swapper's turn.
        /// </summary>
        [Test]
        public void SwapLeavingOpponentPawnOnPromotionRank_WaitsForOpponent_ThenSwapperGoesOn()
        {
            var (engine, swap) = WhiteSwapLeavingBlackPawnOnA1();

            Assert.That(
                swap.Events.OfType<PromotionPendingEvent>().Single().Player,
                Is.EqualTo(PlayerColor.Black)
            );
            Assert.That(engine.Turn.Player, Is.EqualTo(PlayerColor.White));

            var result = engine.Execute(
                PlayerColor.Black,
                new PromoteCommand(WhitePawnE, PieceType.Rook)
            );

            Assert.That(result.IsSuccess, Is.True);
            Assert.That(engine.Board.GetById(WhitePawnE).Type, Is.EqualTo(PieceType.Rook));
            Assert.That(
                result.Events.OfType<TurnEndedEvent>().Single().Player,
                Is.EqualTo(PlayerColor.White)
            );
            Assert.That(engine.Turn.Player, Is.EqualTo(PlayerColor.Black));
        }

        [Test]
        public void ReverseWithBudget_LeavesNoEnPassantForTheUndoneDoubleStep()
        {
            var rules = DefaultRuleSets
                .UnoChessDraw()
                .WithCardEffects(CardKeys.ForKind(CardKind.Reverse), e =>
                    e.Add(new EffectSpec(EffectType.GrantMoves))
                );
            _deck.Draw().Returns(Card.CreateNumber(1), Card.CreateReverse(), Card.CreateNumber(1));
            var (engine, _) = Begin(rules);

            var result = engine.Execute(PlayerColor.Black, new MoveCommand(BlackPawnE, Sq("e5")));

            var granted = result.Events.OfType<BudgetGrantedEvent>().Single();
            Assert.That(granted.Player, Is.EqualTo(PlayerColor.White));
            Assert.That(engine.Board.GetById(BlackPawnE).Square, Is.EqualTo(Sq("e7")));
            Assert.That(granted.EnPassant.HasTarget, Is.False);
        }

        [Test]
        public void DoubleStepWithReverseCardBudget_StillLeavesEnPassant()
        {
            var rules = DefaultRuleSets
                .UnoChessDraw()
                .WithCardEffects(CardKeys.ForKind(CardKind.Reverse), e =>
                    e.Add(new EffectSpec(EffectType.GrantMoves))
                );
            _deck
                .Draw()
                .Returns(
                    Card.CreateNumber(1),
                    Card.CreateNumber(1),
                    Card.CreateNumber(1),
                    Card.CreateNumber(1),
                    Card.CreateNumber(1),
                    Card.CreateReverse(),
                    Card.CreateNumber(1)
                );
            var (engine, _) = Begin(rules);
            engine.Execute(PlayerColor.Black, new MoveCommand(BlackPawnD, Sq("d5")));
            engine.Execute(PlayerColor.White, new MoveCommand(WhitePawnA, Sq("a3")));
            engine.Execute(PlayerColor.Black, new MoveCommand(BlackPawnD, Sq("d4")));
            engine.Execute(PlayerColor.White, new MoveCommand(WhitePawnA, Sq("a4")));
            engine.Execute(PlayerColor.Black, new MoveCommand(BlackPawnH, Sq("h6")));

            var result = engine.Execute(PlayerColor.White, new MoveCommand(WhitePawnE, Sq("e4")));

            var granted = result.Events.OfType<BudgetGrantedEvent>().Single();
            Assert.That(granted.Player, Is.EqualTo(PlayerColor.Black));
            Assert.That(granted.EnPassant.PawnId, Is.EqualTo(WhitePawnE));
            Assert.That(granted.EnPassant.TargetSquare, Is.EqualTo(Sq("e3")));
        }

        [Test]
        public void BudgetGranted_CarriesWhatMoveHighlightsNeed()
        {
            _deck.Draw().Returns(Card.CreateNumber(1), Card.CreateNumber(2), Card.CreateNumber(1));
            var engine = Begin().Engine;

            var result = engine.Execute(PlayerColor.Black, new MoveCommand(BlackPawnE, Sq("e5")));

            var granted = result.Events.OfType<BudgetGrantedEvent>().Single();
            Assert.That(granted.Player, Is.EqualTo(PlayerColor.White));
            Assert.That(granted.IsUniquePerPiece, Is.True);
            Assert.That(granted.EnPassant.PawnId, Is.EqualTo(BlackPawnE));
            Assert.That(granted.EnPassant.TargetSquare, Is.EqualTo(Sq("e6")));
        }

        /// <summary>
        /// A client that mirrors the board and reads the confirmed constraints from the events builds a MoveContext
        /// with the engine's legal moves, unique per piece or not.
        /// </summary>
        [TestCase(true)]
        [TestCase(false)]
        public void MoveContextFromEvents_MatchesEngineLegalMoves(bool isUniquePerPiece)
        {
            var rules = DefaultRuleSets
                .UnoChessDraw()
                .WithCardEffects(CardKeys.ForKind(CardKind.Number), e =>
                    e.SetItem(0, e[0] with { IsUniquePerPiece = isUniquePerPiece })
                );
            _deck.Draw().Returns(Card.CreateNumber(2), Card.CreateNumber(1), Card.CreateNumber(1));
            var (engine, startEvents) = Begin(rules);
            var granted = startEvents.OfType<BudgetGrantedEvent>().Single();

            var result = engine.Execute(PlayerColor.Black, new MoveCommand(BlackPawnE, Sq("e6")));

            var applied = result.Events.OfType<ActionAppliedEvent>().Single();
            var started = startEvents.OfType<GameStartedEvent>().Single();
            var mirror = BoardState.FromPieces(started.Pieces).ApplyAll(applied.Ops);
            var moved = ActionRules.MovedPieceIds(applied.Ops);
            var clientContext = new MoveContext(
                mirror,
                started.Constraints,
                granted.EnPassant,
                ActionRules.LockedPieceIds(granted.IsUniquePerPiece, moved.ToList()),
                granted.Player
            );
            Assert.That(
                ActionRules.GetLegalMoves(clientContext, BlackPawnE).Select(m => m.To),
                Is.EqualTo(engine.GetLegalMoves(BlackPawnE).Select(m => m.To))
            );
            Assert.That(
                engine.GetLegalMoves(BlackPawnE),
                isUniquePerPiece ? Is.Empty : Is.Not.Empty
            );
        }

        [Test]
        public void NoPlayerCanAct_StallsEngine_AndAbortEndsInDraw()
        {
            var engine = Stalled();

            Assert.That(engine.IsStalled, Is.True);
            Assert.That(engine.IsFaulted, Is.False);
            Assert.That(engine.PendingDecision, Is.Null);

            var result = engine.Abort(GameOverReason.Stalled);

            Assert.That(result.IsSuccess, Is.True);
            Assert.That(engine.IsDraw, Is.True);
        }

        [Test]
        public void Rejection_LeavesBoardTurnAndDeckUntouched()
        {
            _deck.Draw().Returns(Card.CreateNumber(1), Card.CreateNumber(1), Card.CreateNumber(1));
            var engine = Begin().Engine;
            var boardBefore = engine.Board;
            var turnBefore = engine.Turn;
            var seqBefore = engine.LastSeq;
            _deck.ClearReceivedCalls();

            var result = engine.Execute(PlayerColor.Black, new MoveCommand(BlackPawnE, Sq("e4")));

            Assert.That(result.Rejection, Is.EqualTo(CommandRejection.IllegalMove));
            Assert.That(engine.LastSeq, Is.EqualTo(seqBefore));
            Assert.That(engine.Board, Is.SameAs(boardBefore));
            Assert.That(engine.Turn, Is.SameAs(turnBefore));
            Assert.That(_deck.ReceivedCalls(), Is.Empty);
        }

        [Test]
        public void ExposedCollections_AreReadOnly()
        {
            var engine = BlackToMove();

            Assert.That(((IList<TurnLog>)engine.TurnLogs).IsReadOnly, Is.True);
            Assert.That(((ICollection<int>)engine.Turn.MovedPieceIds).IsReadOnly, Is.True);
        }
    }
}
