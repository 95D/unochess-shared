using NUnit.Framework;
using UnoChessShared.BattleDomain.Enums;
using UnoChessShared.BattleDomain.Model;
using UnoChessShared.BattleDomain.Tests.Support;
using static UnoChessShared.BattleDomain.Tests.Support.TestBoard;

namespace UnoChessShared.BattleDomain.Tests.Model
{
    /// <summary>
    /// A unit test for <see cref="BoardState"/> equality.
    /// Every field counts, the next piece id included.
    /// </summary>
    [TestFixture]
    [Category(TestCategory.Success)]
    public sealed class BoardStateEqualityTests
    {
        [Test]
        public void Equals_BoardsBuiltApart_AreEqual()
        {
            var first = BoardState.CreateStandard();
            var second = BoardState.CreateStandard();

            Assert.That(second, Is.Not.SameAs(first));
            Assert.That(second, Is.EqualTo(first));
            Assert.That(second.GetHashCode(), Is.EqualTo(first.GetHashCode()));
        }

        [Test]
        public void Equals_MovedPiece_IsNotEqual()
        {
            var board = BoardState.CreateStandard();

            var moved = board.Apply(BoardOps.Move(board.GetById(WhitePawnE), Sq("e4")));

            Assert.That(moved, Is.Not.EqualTo(board));
        }

        /// <summary>
        /// Same pieces on the board, but only one of the boards holds a captured pawn.
        /// </summary>
        [Test]
        public void Equals_DifferentCapturedPieces_IsNotEqual()
        {
            var board = BoardState.CreateStandard();
            var captured = board.Apply(BoardOps.Remove(board.GetById(WhitePawnE)));

            var rebuilt = BoardState.FromPieces(captured.BoardPieces);

            Assert.That(rebuilt.BoardPieces, Is.EqualTo(captured.BoardPieces));
            Assert.That(rebuilt, Is.Not.EqualTo(captured));
        }

        /// <summary>
        /// Undoing a summon restores the pieces but not the next piece id, so the next summon would get another id.
        /// </summary>
        [Test]
        public void Equals_AfterUndoneSummon_IsNotEqual()
        {
            var board = BoardState.CreateStandard();
            var summon = BoardOps.Summon(
                UnusedPieceId,
                PieceType.Knight,
                PlayerColor.White,
                Sq("e4")
            );

            var undone = board.Apply(summon).Apply(BoardOps.Inverse(summon));

            Assert.That(undone.BoardPieces, Is.EqualTo(board.BoardPieces));
            Assert.That(undone, Is.Not.EqualTo(board));
        }

        [Test]
        public void ToString_DrawsTheBoard()
        {
            Assert.That(
                BoardState.CreateStandard().ToString(),
                Is.EqualTo(BoardStateDumper.Dump(BoardState.CreateStandard()))
            );
        }
    }
}
