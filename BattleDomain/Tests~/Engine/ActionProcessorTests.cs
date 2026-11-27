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
    /// A unit test for <see cref="ActionProcessor"/> on sessions whose turn awaits an action.
    /// </summary>
    [TestFixture]
    public sealed class ActionProcessorTests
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
        private BattleSession AtTurnStart(PlayerColor player, Card card, BoardState board = null)
        {
            var session = new BattleSession(DefaultRuleSets.UnoChessDraw(), _deck);
            if (board != null)
                session.Board = board;
            session.History = session.History.Begin(player).BeginCard(card);
            session.Turn = new TurnContext(
                session.History.Current.TurnId,
                player,
                EnPassantInfo.None
            );
            return session;
        }

        /// <summary>
        /// A catalog of piece ids for the hand-built boards of this suite; standard-setup ids come from TestBoard.
        /// </summary>
        private static class Custom
        {
            public const int Pawn = 1;
            public const int Rook = 2;
            public const int Knight = 3;
            public const int WhiteKing = 4;
            public const int BlackKing = 5;
        }

        /// <summary>
        /// Turn 1 of the player awaits actions of the budget under <see cref="DecisionId"/>, unique per piece and optional.
        /// </summary>
        private (BattleSession Session, ActionProcessor Processor) Awaiting(
            PlayerColor player,
            BudgetKind budget,
            int count = 1,
            BoardState board = null
        )
        {
            var session = AtTurnStart(player, Card.CreateNumber(count), board);
            session.Turn = session
                .Turn.GrantBudget(
                    budget,
                    count,
                    new BudgetOptions(isUniquePerPiece: true, isBudgetOptional: true)
                )
                .AwaitAction(DecisionId);
            return (session, new ActionProcessor(session));
        }

        private static PieceSnapshot Piece(
            int id,
            PieceType type,
            PlayerColor owner,
            string square,
            bool hasMoved = false
        ) => new PieceSnapshot(id, type, owner, Sq(square), hasMoved);

        /// <summary>
        /// A rejected action changed nothing on the session and emitted nothing.
        /// </summary>
        private static void AssertRejected(
            BattleSession session,
            Func<CommandRejection> act,
            CommandRejection expected
        )
        {
            var board = session.Board;
            var turn = session.Turn;
            var history = session.History;

            Assert.That(act(), Is.EqualTo(expected));
            Assert.That(session.Board, Is.SameAs(board));
            Assert.That(session.Turn, Is.SameAs(turn));
            Assert.That(session.History, Is.SameAs(history));
            Assert.DoesNotThrow(() => session.Events.RequireEmpty());
        }

        [Test]
        [Category(TestCategory.Success)]
        public void Move_AppliesOpsSpendsBudgetAndAnnounces_WithoutEndingTheTurn()
        {
            var (session, processor) = Awaiting(PlayerColor.Black, BudgetKind.Move);

            var rejection = processor.Move(new MoveCommand(BlackPawnE, Sq("e5")));

            Assert.That(rejection, Is.EqualTo(CommandRejection.None));
            Assert.That(session.Board.GetById(BlackPawnE).Square, Is.EqualTo(Sq("e5")));
            Assert.That(session.Turn.RemainingBudget, Is.EqualTo(0));
            Assert.That(session.Turn.Phase, Is.EqualTo(TurnPhase.AwaitAction));
            Assert.That(session.Turn.MovedPieceIds, Is.EquivalentTo(new[] { BlackPawnE }));
            var applied = (ActionAppliedEvent)session.Events.Flush().Single();
            Assert.That(applied.Kind, Is.EqualTo(ActionKind.Move));
            Assert.That(applied.Player, Is.EqualTo(PlayerColor.Black));
            Assert.That(applied.RemainingBudget, Is.EqualTo(0));
            Assert.That(session.History.CurrentCard.ActionOps, Is.EqualTo(applied.Ops));
        }

        [Test]
        [Category(TestCategory.Success)]
        public void Move_CapturingTheKing_FinishesTheGameForTheMover()
        {
            var board = BoardState.FromPieces(
                new[]
                {
                    Piece(Custom.Rook, PieceType.Rook, PlayerColor.White, "a1"),
                    Piece(Custom.WhiteKing, PieceType.King, PlayerColor.White, "h1"),
                    Piece(Custom.BlackKing, PieceType.King, PlayerColor.Black, "a8"),
                }
            );
            var (session, processor) = Awaiting(PlayerColor.White, BudgetKind.Move, board: board);

            processor.Move(new MoveCommand(Custom.Rook, Sq("a8")));

            Assert.That(session.IsOver, Is.True);
            Assert.That(session.Winner, Is.EqualTo(PlayerColor.White));
            var over = session.Events.Flush().OfType<GameOverEvent>().Single();
            Assert.That(over.Reason, Is.EqualTo(GameOverReason.KingCaptured));
        }

        [Test]
        [Category(TestCategory.Success)]
        public void Move_ToPromotionRank_PausesTheTurnForTheOwner()
        {
            var (session, processor) = Awaiting(
                PlayerColor.White,
                BudgetKind.Move,
                board: PawnBeforePromotion()
            );

            processor.Move(new MoveCommand(Custom.Pawn, Sq("a8")));

            var pending = session.Events.Flush().OfType<PromotionPendingEvent>().Single();
            Assert.That(pending.Player, Is.EqualTo(PlayerColor.White));
            Assert.That(pending.PawnId, Is.EqualTo(Custom.Pawn));
            Assert.That(session.Turn.Phase, Is.EqualTo(TurnPhase.AwaitPromotion));
            Assert.That(
                session.Turn.PendingDecision,
                Is.EqualTo(
                    PendingDecision.ForPromotion(pending.Seq, PlayerColor.White, Custom.Pawn)
                )
            );
        }

        [Test]
        [Category(TestCategory.Success)]
        public void Promote_ChangesTheType_AndReopensTheActionWaitUnderItsSeq()
        {
            var (session, processor) = Awaiting(
                PlayerColor.White,
                BudgetKind.Move,
                board: PawnBeforePromotion()
            );
            processor.Move(new MoveCommand(Custom.Pawn, Sq("a8")));
            session.Events.Flush();

            processor.Promote(PieceType.Knight);

            Assert.That(session.Board.GetById(Custom.Pawn).Type, Is.EqualTo(PieceType.Knight));
            var promotion = (ActionAppliedEvent)session.Events.Flush().Single();
            Assert.That(promotion.Kind, Is.EqualTo(ActionKind.Promotion));
            Assert.That(promotion.Ops.Single().Type, Is.EqualTo(BoardOpType.ChangeType));
            Assert.That(session.Turn.Phase, Is.EqualTo(TurnPhase.AwaitAction));
            Assert.That(session.Turn.PendingDecision.Id, Is.EqualTo(promotion.Seq));
            Assert.That(session.History.CurrentCard.ActionOps, Has.Length.EqualTo(2));
        }

        [Test]
        [Category(TestCategory.Success)]
        public void Summon_PlacesANewPieceInTheHomeZone()
        {
            var board = BoardState.FromPieces(
                new[]
                {
                    Piece(Custom.WhiteKing, PieceType.King, PlayerColor.White, "e1"),
                    Piece(Custom.BlackKing, PieceType.King, PlayerColor.Black, "e8"),
                }
            );
            var (session, processor) = Awaiting(PlayerColor.White, BudgetKind.Summon, board: board);

            var rejection = processor.Summon(new SummonCommand(PieceType.Pawn, Sq("e2")));

            Assert.That(rejection, Is.EqualTo(CommandRejection.None));
            var summoned = session.Board.GetBySquare(Sq("e2"));
            Assert.That(summoned.Type, Is.EqualTo(PieceType.Pawn));
            Assert.That(summoned.Owner, Is.EqualTo(PlayerColor.White));
            Assert.That(
                ((ActionAppliedEvent)session.Events.Flush().Single()).Kind,
                Is.EqualTo(ActionKind.Summon)
            );
        }

        [Test]
        [Category(TestCategory.Success)]
        public void Swap_ExchangesSquaresAndOwners()
        {
            var (session, processor) = Awaiting(PlayerColor.Black, BudgetKind.Swap);
            var knightSquare = session.Board.GetById(BlackKnightB).Square;
            var bishopSquare = session.Board.GetById(WhiteBishopC).Square;

            var rejection = processor.Swap(new SwapCommand(BlackKnightB, WhiteBishopC));

            Assert.That(rejection, Is.EqualTo(CommandRejection.None));
            Assert.That(session.Board.GetById(BlackKnightB).Square, Is.EqualTo(bishopSquare));
            Assert.That(session.Board.GetById(WhiteBishopC).Square, Is.EqualTo(knightSquare));
            Assert.That(session.Board.GetById(BlackKnightB).Owner, Is.EqualTo(PlayerColor.White));
            Assert.That(session.Board.GetById(WhiteBishopC).Owner, Is.EqualTo(PlayerColor.Black));
        }

        [Test]
        [Category(TestCategory.Success)]
        public void Swap_LeavingOpponentPawnOnItsPromotionRank_PausesTheTurnForTheOpponent()
        {
            var board = BoardState.FromPieces(
                new[]
                {
                    Piece(Custom.Pawn, PieceType.Pawn, PlayerColor.White, "e2"),
                    Piece(Custom.Knight, PieceType.Knight, PlayerColor.Black, "a1"),
                    Piece(Custom.WhiteKing, PieceType.King, PlayerColor.White, "h1"),
                    Piece(Custom.BlackKing, PieceType.King, PlayerColor.Black, "h8"),
                }
            );
            var (session, processor) = Awaiting(PlayerColor.White, BudgetKind.Swap, board: board);

            processor.Swap(new SwapCommand(Custom.Pawn, Custom.Knight));

            Assert.That(session.Turn.Player, Is.EqualTo(PlayerColor.White));
            Assert.That(session.Turn.Phase, Is.EqualTo(TurnPhase.AwaitPromotion));
            Assert.That(session.Turn.PendingDecision.Player, Is.EqualTo(PlayerColor.Black));
            Assert.That(session.Turn.PendingDecision.PawnId, Is.EqualTo(Custom.Pawn));
        }

        [Test]
        [Category(TestCategory.Failure)]
        public void Move_OnSummonBudget_IsCardDisallowsMove()
        {
            var (session, processor) = Awaiting(PlayerColor.Black, BudgetKind.Summon);

            AssertRejected(
                session,
                () => processor.Move(new MoveCommand(BlackPawnE, Sq("e5"))),
                CommandRejection.CardDisallowsMove
            );
        }

        [Test]
        [Category(TestCategory.Failure)]
        public void Summon_OnMoveBudget_IsCardDisallowsSummon()
        {
            var (session, processor) = Awaiting(PlayerColor.Black, BudgetKind.Move);

            AssertRejected(
                session,
                () => processor.Summon(new SummonCommand(PieceType.Pawn, Sq("e6"))),
                CommandRejection.CardDisallowsSummon
            );
        }

        [Test]
        [Category(TestCategory.Failure)]
        public void Swap_OnMoveBudget_IsCardDisallowsSwap()
        {
            var (session, processor) = Awaiting(PlayerColor.Black, BudgetKind.Move);

            AssertRejected(
                session,
                () => processor.Swap(new SwapCommand(BlackKnightB, WhiteBishopC)),
                CommandRejection.CardDisallowsSwap
            );
        }

        /// <summary>
        /// Rule rejections are covered case by case in ActionRulesTests; here one per action shows the processor passes them through.
        /// </summary>
        [TestCase(WhitePawnE, "e4", CommandRejection.NotYourPiece)]
        [TestCase(BlackPawnE, "e4", CommandRejection.IllegalMove)]
        [Category(TestCategory.Failure)]
        public void Move_RejectedByRules_IsPassedThrough(
            int pieceId,
            string to,
            CommandRejection expected
        )
        {
            var (session, processor) = Awaiting(PlayerColor.Black, BudgetKind.Move);

            AssertRejected(
                session,
                () => processor.Move(new MoveCommand(pieceId, Sq(to))),
                expected
            );
        }

        [Test]
        [Category(TestCategory.Failure)]
        public void Summon_RejectedByRules_IsPassedThrough()
        {
            var (session, processor) = Awaiting(PlayerColor.Black, BudgetKind.Summon);

            AssertRejected(
                session,
                () => processor.Summon(new SummonCommand(PieceType.Pawn, Sq("e5"))),
                CommandRejection.OutsideHomeZone
            );
        }

        [Test]
        [Category(TestCategory.Failure)]
        public void Swap_RejectedByRules_IsPassedThrough()
        {
            var (session, processor) = Awaiting(PlayerColor.Black, BudgetKind.Swap);

            AssertRejected(
                session,
                () => processor.Swap(new SwapCommand(BlackKing, WhiteRookA)),
                CommandRejection.KingCannotBeSwapped
            );
        }

        [Test]
        [Category(TestCategory.Failure)]
        public void Move_SamePieceTwiceUnderUniqueBudget_IsPieceAlreadyMoved()
        {
            var (session, processor) = Awaiting(PlayerColor.Black, BudgetKind.Move, count: 2);
            processor.Move(new MoveCommand(BlackPawnE, Sq("e6")));
            session.Events.Flush();

            AssertRejected(
                session,
                () => processor.Move(new MoveCommand(BlackPawnE, Sq("e5"))),
                CommandRejection.PieceAlreadyMoved
            );
        }

        [Test]
        [Category(TestCategory.Failure)]
        public void Move_RookAgainAfterCastling_IsPieceAlreadyMoved()
        {
            var board = BoardState.FromPieces(
                new[]
                {
                    Piece(Custom.BlackKing, PieceType.King, PlayerColor.Black, "e8"),
                    Piece(Custom.Rook, PieceType.Rook, PlayerColor.Black, "h8"),
                    Piece(Custom.WhiteKing, PieceType.King, PlayerColor.White, "e1"),
                }
            );
            var (session, processor) = Awaiting(
                PlayerColor.Black,
                BudgetKind.Move,
                count: 2,
                board: board
            );
            var castle = processor.Move(new MoveCommand(Custom.BlackKing, Sq("g8")));
            Assert.That(castle, Is.EqualTo(CommandRejection.None));
            Assert.That(session.Board.GetById(Custom.Rook).Square, Is.EqualTo(Sq("f8")));
            session.Events.Flush();

            AssertRejected(
                session,
                () => processor.Move(new MoveCommand(Custom.Rook, Sq("f5"))),
                CommandRejection.PieceAlreadyMoved
            );
        }

        /// <summary>
        /// A White pawn one step from its promotion rank, with both kings away from it.
        /// </summary>
        private static BoardState PawnBeforePromotion() =>
            BoardState.FromPieces(
                new[]
                {
                    Piece(Custom.Pawn, PieceType.Pawn, PlayerColor.White, "a7", hasMoved: true),
                    Piece(Custom.WhiteKing, PieceType.King, PlayerColor.White, "e1"),
                    Piece(Custom.BlackKing, PieceType.King, PlayerColor.Black, "e8"),
                }
            );
    }
}
