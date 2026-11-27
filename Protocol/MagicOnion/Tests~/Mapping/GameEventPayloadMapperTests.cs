using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using MessagePack;
using NUnit.Framework;
using UnoChessShared.BattleDomain.BoardSquare;
using UnoChessShared.BattleDomain.Enums;
using UnoChessShared.BattleDomain.Event;
using UnoChessShared.BattleDomain.Model;
using UnoChessShared.BattleDomain.Rule;
using UnoChessShared.BattleDomain.Spec;
using UnoChessShared.Protocol.Mapping;
using UnoChessShared.Protocol.Payloads.Battle.Event;
using UnoChessShared.Protocol.Tests.Support;

namespace UnoChessShared.Protocol.Tests.Mapping
{
    /// <summary>
    /// A unit test for <see cref="GameEventPayloadMapper"/>.
    /// </summary>
    [TestFixture]
    public sealed class GameEventPayloadMapperTests
    {
        private static PieceTransitionState State(
            PieceType type,
            PlayerColor owner,
            string square,
            PieceChannel channel
        ) =>
            new PieceTransitionState(
                type,
                owner,
                square == null ? SquareIndex.None : SquareIndex.FromAlgebraic(square),
                true,
                channel
            );

        private static readonly ImmutableArray<BoardOp> SomeOps = ImmutableArray.Create(
            new BoardOp(
                BoardOpType.Remove,
                13,
                State(PieceType.Pawn, PlayerColor.White, "e2", PieceChannel.Board),
                State(PieceType.Pawn, PlayerColor.White, null, PieceChannel.Captured)
            ),
            new BoardOp(
                BoardOpType.Move,
                29,
                State(PieceType.Pawn, PlayerColor.Black, "e5", PieceChannel.Board),
                State(PieceType.Pawn, PlayerColor.Black, "e4", PieceChannel.Board)
            ),
            new BoardOp(
                BoardOpType.Restore,
                33,
                State(PieceType.Knight, PlayerColor.Black, null, PieceChannel.None),
                State(PieceType.Knight, PlayerColor.Black, "e6", PieceChannel.Board)
            ),
            new BoardOp(
                BoardOpType.Swap,
                1,
                State(PieceType.Rook, PlayerColor.White, "a1", PieceChannel.Board),
                State(PieceType.Rook, PlayerColor.White, "a8", PieceChannel.Board),
                17
            )
        );

        private static IEnumerable<TestCaseData> EveryEventType()
        {
            yield return Case(
                new GameStartedEvent(
                    1,
                    "uno-chess-draw",
                    PlayerColor.Black,
                    BoardState.CreateStandard().BoardPieces.ToImmutableArray(),
                    100,
                    new ConstraintSpec { HomeRanks = 3, IsEnPassantEnabled = false }
                )
            );
            yield return Case(new TurnStartedEvent(2, 1, PlayerColor.Black));
            yield return Case(
                new CardDrawnEvent(3, 1, PlayerColor.Black, new Card(7, CardKind.Number, 3), 99)
            );
            yield return Case(
                new BudgetGrantedEvent(
                    4,
                    1,
                    PlayerColor.Black,
                    BudgetKind.Move,
                    3,
                    true,
                    false,
                    new EnPassantInfo(SquareIndex.FromAlgebraic("e3"), 13)
                )
            );
            yield return Case(
                new ActionAppliedEvent(5, 1, PlayerColor.Black, ActionKind.Move, SomeOps, 2)
            );
            yield return Case(
                new PromotionPendingEvent(
                    6,
                    1,
                    PlayerColor.White,
                    13,
                    SquareIndex.FromAlgebraic("e8")
                )
            );
            yield return Case(
                new CardRevertedEvent(7, 2, PlayerColor.White, 1, RevertDirection.Replay, SomeOps)
            );
            yield return Case(new TurnEndedEvent(8, 2, PlayerColor.White, TurnEndReason.Timeout));
            yield return Case(new GameOverEvent(9, 2, PlayerColor.None, GameOverReason.Stalled));
        }

        private static TestCaseData Case(GameEvent e) =>
            new TestCaseData(e).SetName(e.GetType().Name);

        private static byte[] ToBytes(GameEvent e) =>
            MessagePackSerializer.Serialize<GameEventPayload>(GameEventPayloadMapper.ToWire(e));

        [TestCaseSource(nameof(EveryEventType))]
        [Category(TestCategory.Success)]
        public void Event_RoundTripsThroughMessagePack(GameEvent e)
        {
            var bytes = ToBytes(e);

            var back = GameEventPayloadMapper.ToDomain(
                MessagePackSerializer.Deserialize<GameEventPayload>(bytes)
            );

            Assert.That(back.GetType(), Is.EqualTo(e.GetType()));
            Assert.That(back, Is.EqualTo(e));
            Assert.That(ToBytes(back), Is.EqualTo(bytes));
        }

        [Test]
        [Category(TestCategory.Success)]
        public void EveryEventType_IsCovered()
        {
            var covered = EveryEventType().Select(c => c.Arguments[0].GetType()).ToList();
            var all = typeof(GameEvent)
                .Assembly.GetTypes()
                .Where(t => t.IsSubclassOf(typeof(GameEvent)) && !t.IsAbstract);

            Assert.That(covered, Is.EquivalentTo(all));
        }

        [Test]
        [Category(TestCategory.Exception)]
        public void ToWire_Null_Throws()
        {
            Assert.Throws<ArgumentNullException>(() =>
                GameEventPayloadMapper.ToWire((GameEvent)null)
            );
        }

        [Test]
        [Category(TestCategory.Exception)]
        public void ToDomain_Null_Throws()
        {
            Assert.Throws<ArgumentNullException>(() =>
                GameEventPayloadMapper.ToDomain((GameEventPayload)null)
            );
        }

        [Test]
        [Category(TestCategory.Success)]
        public void NullEventList_ReadsAsEmpty()
        {
            Assert.That(GameEventPayloadMapper.ToWire((IReadOnlyList<GameEvent>)null), Is.Empty);
            Assert.That(
                GameEventPayloadMapper.ToDomain((IReadOnlyList<GameEventPayload>)null),
                Is.Empty
            );
        }

        [Test]
        [Category(TestCategory.Success)]
        public void MissingPiecesInPayload_ReadAsEmpty()
        {
            var payload = new GameStartedEventPayload
            {
                Seq = 1,
                Pieces = null,
                Constraints = ConstraintsPayloadMapper.ToWire(new ConstraintSpec()),
            };

            var started = (GameStartedEvent)GameEventPayloadMapper.ToDomain(payload);

            Assert.That(started.Pieces, Is.Empty);
        }
    }
}
