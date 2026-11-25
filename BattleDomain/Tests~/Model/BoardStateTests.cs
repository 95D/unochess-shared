using System;
using NUnit.Framework;
using UnoChessShared.BattleDomain.BoardSquare;
using UnoChessShared.BattleDomain.Enums;
using UnoChessShared.BattleDomain.Model;
using UnoChessShared.BattleDomain.Tests.Support;
using static UnoChessShared.BattleDomain.Tests.Support.TestBoard;

namespace UnoChessShared.BattleDomain.Tests.Model
{
    /// <summary>
    /// A unit test for <see cref="BoardState"/>.
    /// Covers the integrity checks that reject an op which does not fit the board.
    /// </summary>
    [TestFixture]
    [Category(TestCategory.Exception)]
    public sealed class BoardStateTests
    {
        [Test]
        public void Apply_MoveOffTheBoard_Throws()
        {
            var board = BoardState.CreateStandard();

            Assert.Throws<InvalidOperationException>(() =>
                board.Apply(BoardOps.Move(board.GetById(WhitePawnE), SquareIndex.Count))
            );
        }

        [Test]
        public void Apply_RemoveWithWrongRecordedState_Throws()
        {
            var board = BoardState.CreateStandard();
            var pawn = board.GetById(WhitePawnE);
            var remove = BoardOps.Remove(
                pawn with
                {
                    Type = PieceType.Queen,
                    Owner = PlayerColor.Black,
                }
            );

            Assert.Throws<InvalidOperationException>(() => board.Apply(remove));
        }

        [TestCase(PieceType.None, PlayerColor.White)]
        [TestCase(PieceType.Rook, PlayerColor.None)]
        [TestCase((PieceType)99, PlayerColor.White)]
        [TestCase(PieceType.Rook, (PlayerColor)99)]
        public void Apply_RestoreWithoutDefinedTypeOrOwner_Throws(PieceType type, PlayerColor owner)
        {
            var restore = BoardOps.Restore(
                new PieceSnapshot(PieceIds.First, type, owner, Sq("a1"), false)
            );

            Assert.Throws<InvalidOperationException>(() => BoardState.Empty.Apply(restore));
        }

        [TestCase(0)]
        [TestCase(PieceIds.None)]
        public void Apply_RestoreWithNonPositiveId_Throws(int pieceId)
        {
            var restore = BoardOps.Restore(
                new PieceSnapshot(pieceId, PieceType.Rook, PlayerColor.White, Sq("a1"), false)
            );

            Assert.Throws<InvalidOperationException>(() => BoardState.Empty.Apply(restore));
        }

        [Test]
        public void Apply_MoveOntoAnOccupiedSquare_Throws()
        {
            var board = BoardState.CreateStandard();

            Assert.Throws<InvalidOperationException>(() =>
                board.Apply(BoardOps.Move(board.GetById(WhitePawnE), Sq("e7")))
            );
        }

        [Test]
        public void Apply_UndefinedChannel_Throws()
        {
            var board = BoardState.CreateStandard();
            var remove = BoardOps.Remove(board.GetById(WhitePawnE));
            var lost = remove with { After = remove.After with { Channel = (PieceChannel)99 } };

            Assert.Throws<InvalidOperationException>(() => board.Apply(lost));
        }

        [Test]
        public void Apply_SwapWithoutItsOtherPiece_Throws()
        {
            var board = BoardState.CreateStandard();
            var swap = BoardOps.Swap(board.GetById(WhitePawnE), board.GetById(BlackPawnE));

            Assert.Throws<InvalidOperationException>(() =>
                board.Apply(swap with { OtherPieceId = BlackPawnA })
            );
        }

        [Test]
        public void Apply_SwapWithoutTypeOrOwner_Throws()
        {
            var board = BoardState.CreateStandard();
            var swap = BoardOps.Swap(board.GetById(WhitePawnE), board.GetById(BlackPawnE));
            var faceless = swap with
            {
                After = swap.After with { Type = PieceType.None, Owner = PlayerColor.None },
            };

            Assert.Throws<InvalidOperationException>(() => board.Apply(faceless));
        }

        [Test]
        public void Apply_SwapWithItself_Throws()
        {
            var board = BoardState.CreateStandard();
            var pawn = board.GetById(WhitePawnE);

            Assert.Throws<InvalidOperationException>(() => board.Apply(BoardOps.Swap(pawn, pawn)));
        }

        /// <summary>
        /// The second op records the pawn on its starting square, but the first op has already moved it.
        /// </summary>
        [Test]
        public void ApplyAll_OpRecordedBeforeAnEarlierOp_Throws()
        {
            var board = BoardState.CreateStandard();
            var pawn = board.GetById(WhitePawnE);
            var ops = new[] { BoardOps.Move(pawn, Sq("e4")), BoardOps.Move(pawn, Sq("e3")) };

            Assert.Throws<InvalidOperationException>(() => board.ApplyAll(ops));
        }
    }
}
