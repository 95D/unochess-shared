using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnoChessShared.BattleDomain.Enums;
using UnoChessShared.BattleDomain.Model;
using UnoChessShared.BattleDomain.Tests.Support;
using static UnoChessShared.BattleDomain.Tests.Support.TestBoard;

namespace UnoChessShared.BattleDomain.Tests.Model
{
    /// <summary>
    /// A unit test for <see cref="BoardOps"/>.
    /// </summary>
    [TestFixture]
    [Category(TestCategory.Success)]
    public sealed class BoardOpsTests
    {
        /// <summary>
        /// One op of every type that applies to the standard board, built from the board's own pieces.
        /// </summary>
        private static IEnumerable<TestCaseData> EveryOpType()
        {
            yield return OpCase(BoardOpType.Move, b =>
                BoardOps.Move(b.GetById(WhitePawnE), Sq("e4"))
            );
            yield return OpCase(BoardOpType.Remove, b => BoardOps.Remove(b.GetById(BlackPawnE)));
            yield return OpCase(BoardOpType.Restore, _ =>
                BoardOps.Restore(
                    new PieceSnapshot(
                        UnusedPieceId,
                        PieceType.Knight,
                        PlayerColor.Black,
                        Sq("e4"),
                        true
                    )
                )
            );
            yield return OpCase(BoardOpType.ChangeType, b =>
                BoardOps.ChangeType(b.GetById(WhitePawnE), PieceType.Queen)
            );
            yield return OpCase(BoardOpType.ChangeOwner, b =>
                BoardOps.ChangeOwner(b.GetById(WhitePawnE), PlayerColor.Black)
            );
            yield return OpCase(BoardOpType.Swap, b =>
                BoardOps.Swap(b.GetById(WhitePawnE), b.GetById(BlackPawnE))
            );
        }

        private static TestCaseData OpCase(BoardOpType type, Func<BoardState, BoardOp> build) =>
            new TestCaseData(build).SetName(type.ToString());

        [Test]
        public void EveryOpType_IsCovered()
        {
            var covered = new HashSet<BoardOpType>();
            foreach (var data in EveryOpType())
                covered.Add(
                    ((Func<BoardState, BoardOp>)data.Arguments[0])(BoardState.CreateStandard()).Type
                );

            Assert.That(
                covered,
                Is.EquivalentTo((BoardOpType[])Enum.GetValues(typeof(BoardOpType)))
            );
        }

        [Test]
        public void UndoneSummon_LeavesTheBoardState_InsteadOfBeingCaptured()
        {
            var board = BoardState.CreateStandard();
            var summon = BoardOps.Summon(
                UnusedPieceId,
                PieceType.Knight,
                PlayerColor.Black,
                Sq("e4")
            );
            board = board.Apply(summon);

            board = board.Apply(BoardOps.Inverse(summon));

            Assert.That(board.GetById(UnusedPieceId), Is.Null);
            Assert.That(board.GetById(UnusedPieceId, PieceChannel.Captured), Is.Null);
        }

        [Test]
        public void UndoneCapture_ReturnsThePieceFromTheCaptured()
        {
            var board = BoardState.CreateStandard();
            var capture = BoardOps.Remove(board.GetById(BlackPawnE));
            board = board.Apply(capture);
            Assert.That(board.GetById(BlackPawnE, PieceChannel.Captured), Is.Not.Null);

            board = board.Apply(BoardOps.Inverse(capture));

            Assert.That(board.GetById(BlackPawnE, PieceChannel.Captured), Is.Null);
            Assert.That(board.GetById(BlackPawnE).Square, Is.EqualTo(Sq("e7")));
        }

        [TestCaseSource(nameof(EveryOpType))]
        public void Inverse_UndoesOpOnBoard(Func<BoardState, BoardOp> build)
        {
            var board = BoardState.CreateStandard();
            var before = board.BoardPieces.ToList();
            var op = build(board);

            board = board.Apply(op);
            Assert.That(board.BoardPieces, Is.Not.EqualTo(before));

            board = board.Apply(BoardOps.Inverse(op));
            Assert.That(board.BoardPieces, Is.EqualTo(before));
        }
    }
}
