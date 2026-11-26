using System.Collections.Immutable;
using NUnit.Framework;
using UnoChessShared.BattleDomain.Model;
using UnoChessShared.BattleDomain.Rule;
using UnoChessShared.BattleDomain.Tests.Support;
using static UnoChessShared.BattleDomain.Tests.Support.TestBoard;

namespace UnoChessShared.BattleDomain.Tests.Rule
{
    /// <summary>
    /// A unit test for <see cref="ChessRules.FindEnPassant"/>.
    /// Only the opponent's last move counts.
    /// </summary>
    [TestFixture]
    [Category(TestCategory.Success)]
    public sealed class EnPassantTests
    {
        private static readonly BoardState Start = BoardState.CreateStandard();

        /// <summary>
        /// A move of a piece from its square in the standard setup.
        /// </summary>
        private static BoardOp MoveFromStart(int pieceId, string to) =>
            BoardOps.Move(Start.GetById(pieceId), Sq(to));

        /// <summary>
        /// Applies the ops to a standard board and returns the en passant target they leave.
        /// </summary>
        private static EnPassantInfo FindAfter(params BoardOp[] ops)
        {
            var board = BoardState.CreateStandard().ApplyAll(ops);
            return ChessRules.FindEnPassant(board, ImmutableArray.Create(ops));
        }

        [Test]
        public void LastMoveIsPawnDoubleStep_TargetsTheSkippedSquare()
        {
            var target = FindAfter(MoveFromStart(BlackPawnE, "e5"));

            Assert.That(target.HasTarget, Is.True);
            Assert.That(target.TargetSquare, Is.EqualTo(Sq("e6")));
            Assert.That(target.PawnId, Is.EqualTo(BlackPawnE));
        }

        [Test]
        public void LastMoveIsPawnSingleStep_HasNoTarget()
        {
            var target = FindAfter(MoveFromStart(BlackPawnE, "e6"));

            Assert.That(target.HasTarget, Is.False);
        }

        [Test]
        public void DoubleStepFollowedByAnotherMove_HasNoTarget()
        {
            var target = FindAfter(
                MoveFromStart(BlackPawnE, "e5"),
                MoveFromStart(BlackPawnD, "d6")
            );

            Assert.That(target.HasTarget, Is.False);
        }

        [Test]
        public void TwoDoubleSteps_TargetsOnlyTheLastOne()
        {
            var target = FindAfter(
                MoveFromStart(BlackPawnD, "d5"),
                MoveFromStart(BlackPawnE, "e5")
            );

            Assert.That(target.PawnId, Is.EqualTo(BlackPawnE));
            Assert.That(target.TargetSquare, Is.EqualTo(Sq("e6")));
        }

        [Test]
        public void NoMoveOps_HasNoTarget()
        {
            Assert.That(
                ChessRules
                    .FindEnPassant(BoardState.CreateStandard(), ImmutableArray<BoardOp>.Empty)
                    .HasTarget,
                Is.False
            );
        }
    }
}
