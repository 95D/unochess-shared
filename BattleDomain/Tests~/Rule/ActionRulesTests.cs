using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using NUnit.Framework;
using UnoChessShared.BattleDomain.BoardSquare;
using UnoChessShared.BattleDomain.Enums;
using UnoChessShared.BattleDomain.Model;
using UnoChessShared.BattleDomain.Rule;
using UnoChessShared.BattleDomain.Spec;
using UnoChessShared.BattleDomain.Tests.Support;
using static UnoChessShared.BattleDomain.Tests.Support.TestBoard;

namespace UnoChessShared.BattleDomain.Tests.Rule
{
    /// <summary>
    /// A unit test for <see cref="ActionRules"/>.
    /// </summary>
    [TestFixture]
    public sealed class ActionRulesTests
    {
        private static readonly int[] NoLockedPieces = Array.Empty<int>();

        /// <summary>
        /// A catalog of piece ids for the hand-built boards of this suite; standard-setup ids come from TestBoard.
        /// </summary>
        private static class Custom
        {
            public const int WhiteKing = 1;
            public const int WhitePawn = 2;
            public const int BlackKing = 3;
            public const int BlackPawn = 4;
            public const int BlackRook = 5;
        }

        private static MoveContext BlackMoveContext(
            BoardState board,
            IReadOnlyCollection<int> lockedPieceIds
        ) =>
            new MoveContext(
                board,
                new ConstraintSpec(),
                EnPassantInfo.None,
                lockedPieceIds,
                PlayerColor.Black
            );

        private static BoardState StandardWithout(params int[] pieceIds)
        {
            var board = BoardState.CreateStandard();
            foreach (var id in pieceIds)
                board = board.Apply(BoardOps.Remove(board.GetById(id)));
            return board;
        }

        private static BoardState KingsAndPawns() =>
            BoardState.FromPieces(
                new[]
                {
                    new PieceSnapshot(
                        Custom.WhiteKing,
                        PieceType.King,
                        PlayerColor.White,
                        Sq("e1"),
                        false
                    ),
                    new PieceSnapshot(
                        Custom.WhitePawn,
                        PieceType.Pawn,
                        PlayerColor.White,
                        Sq("a2"),
                        false
                    ),
                    new PieceSnapshot(
                        Custom.BlackKing,
                        PieceType.King,
                        PlayerColor.Black,
                        Sq("e8"),
                        false
                    ),
                    new PieceSnapshot(
                        Custom.BlackPawn,
                        PieceType.Pawn,
                        PlayerColor.Black,
                        Sq("a7"),
                        false
                    ),
                }
            );

        [Test]
        [Category(TestCategory.Success)]
        public void ValidateMove_Legal_ReturnsTheCandidate()
        {
            var board = BoardState.CreateStandard();

            var rejection = ActionRules.ValidateMove(
                BlackMoveContext(board, NoLockedPieces),
                BlackPawnE,
                Sq("e5"),
                out var move
            );

            Assert.That(rejection, Is.EqualTo(CommandRejection.None));
            Assert.That(move.To, Is.EqualTo(Sq("e5")));
        }

        [TestCase(WhitePawnE, "e4", CommandRejection.NotYourPiece)]
        [TestCase(BlackPawnE, "e4", CommandRejection.IllegalMove)]
        [TestCase(UnusedPieceId, "e5", CommandRejection.PieceNotFound)]
        [Category(TestCategory.Failure)]
        public void ValidateMove_Invalid_IsRejected(
            int pieceId,
            string to,
            CommandRejection expected
        )
        {
            var rejection = ActionRules.ValidateMove(
                BlackMoveContext(BoardState.CreateStandard(), NoLockedPieces),
                pieceId,
                Sq(to),
                out _
            );

            Assert.That(rejection, Is.EqualTo(expected));
        }

        [Test]
        [Category(TestCategory.Success)]
        public void HasAnyLegalMove_FollowsLockedPieces()
        {
            var board = BoardState.FromPieces(
                new[]
                {
                    new PieceSnapshot(
                        Custom.WhiteKing,
                        PieceType.King,
                        PlayerColor.White,
                        Sq("a1"),
                        true
                    ),
                    new PieceSnapshot(
                        Custom.BlackKing,
                        PieceType.King,
                        PlayerColor.Black,
                        Sq("h8"),
                        true
                    ),
                }
            );

            Assert.That(
                ActionRules.HasAnyLegalMove(BlackMoveContext(board, NoLockedPieces)),
                Is.True
            );
            Assert.That(
                ActionRules.HasAnyLegalMove(BlackMoveContext(board, new[] { Custom.BlackKing })),
                Is.False
            );
        }

        [Test]
        [Category(TestCategory.Success)]
        public void BuildMoveOps_CaptureOnPromotionRank_RemovesThenMoves()
        {
            var board = BoardState.FromPieces(
                new[]
                {
                    new PieceSnapshot(
                        Custom.WhiteKing,
                        PieceType.King,
                        PlayerColor.White,
                        Sq("a1"),
                        true
                    ),
                    new PieceSnapshot(
                        Custom.BlackKing,
                        PieceType.King,
                        PlayerColor.Black,
                        Sq("h1"),
                        true
                    ),
                    new PieceSnapshot(
                        Custom.WhitePawn,
                        PieceType.Pawn,
                        PlayerColor.White,
                        Sq("g7"),
                        true
                    ),
                    new PieceSnapshot(
                        Custom.BlackRook,
                        PieceType.Rook,
                        PlayerColor.Black,
                        Sq("h8"),
                        true
                    ),
                }
            );
            var pawn = board.GetById(Custom.WhitePawn);
            var move = ChessRules
                .GetMoveTargets(board, pawn, new ConstraintSpec(), EnPassantInfo.None)
                .Single(m => m.To == Sq("h8"));

            var ops = ActionRules.BuildMoveOps(board, pawn, move);

            Assert.That(move.IsPromotion, Is.True);
            Assert.That(
                ops.Select(op => op.Type),
                Is.EqualTo(new[] { BoardOpType.Remove, BoardOpType.Move })
            );
        }

        [Test]
        [Category(TestCategory.Success)]
        public void FindPromotingPawn_AfterMoveOntoPromotionRank_IsThePawn()
        {
            var board = StandardWithout(BlackPawnE, BlackKing);
            var ops = ImmutableArray.Create(BoardOps.Move(board.GetById(WhitePawnE), Sq("e8")));

            Assert.That(
                ActionRules.FindPromotingPawn(board.ApplyAll(ops), ops),
                Is.EqualTo(WhitePawnE)
            );
        }

        [Test]
        [Category(TestCategory.Success)]
        public void FindPromotingPawn_AfterOrdinaryMove_IsNone()
        {
            var board = BoardState.CreateStandard();
            var ops = ImmutableArray.Create(BoardOps.Move(board.GetById(WhitePawnE), Sq("e4")));

            Assert.That(
                ActionRules.FindPromotingPawn(board.ApplyAll(ops), ops),
                Is.EqualTo(PieceIds.None)
            );
        }

        [Test]
        [Category(TestCategory.Success)]
        public void BuildSwapOps_ExchangesSquaresThenOwners()
        {
            var board = BoardState.CreateStandard();

            var ops = ActionRules.BuildSwapOps(
                board.GetById(BlackKnightB),
                board.GetById(WhiteRookA)
            );

            Assert.That(
                ops.Select(op => op.Type),
                Is.EqualTo(
                    new[] { BoardOpType.Swap, BoardOpType.ChangeOwner, BoardOpType.ChangeOwner }
                )
            );
        }

        [TestCase(true, new[] { 7 })]
        [TestCase(false, new int[0])]
        [Category(TestCategory.Success)]
        public void LockedPieceIds_AreTheMovedOnesOnlyWhenUniquePerPiece(
            bool isUniquePerPiece,
            int[] expected
        )
        {
            Assert.That(
                ActionRules.LockedPieceIds(isUniquePerPiece, new[] { 7 }),
                Is.EqualTo(expected)
            );
        }

        [Test]
        [Category(TestCategory.Failure)]
        public void ValidateMove_LockedPiece_IsPieceAlreadyMoved()
        {
            var rejection = ActionRules.ValidateMove(
                BlackMoveContext(BoardState.CreateStandard(), new[] { BlackPawnE }),
                BlackPawnE,
                Sq("e5"),
                out _
            );

            Assert.That(rejection, Is.EqualTo(CommandRejection.PieceAlreadyMoved));
        }

        [Test]
        [Category(TestCategory.Success)]
        public void GetLegalMoves_LockedPiece_IsEmpty()
        {
            var moves = ActionRules.GetLegalMoves(
                BlackMoveContext(BoardState.CreateStandard(), new[] { BlackPawnE }),
                BlackPawnE
            );

            Assert.That(moves, Is.Empty);
        }

        [Test]
        [Category(TestCategory.Success)]
        public void ValidateSummon_OnEmptyHomeSquare_IsAllowed()
        {
            var board = StandardWithout(BlackPawnE);

            var rejection = ActionRules.ValidateSummon(
                board,
                new ConstraintSpec(),
                PlayerColor.Black,
                PieceType.Knight,
                Sq("e7")
            );

            Assert.That(rejection, Is.EqualTo(CommandRejection.None));
        }

        [TestCase(PieceType.King, "e7", CommandRejection.KingCannotBeSummoned)]
        [TestCase(PieceType.Knight, "e6", CommandRejection.OutsideHomeZone)]
        [TestCase(PieceType.Knight, "d7", CommandRejection.SquareOccupied)]
        [TestCase(PieceType.Queen, "e7", CommandRejection.OwnershipLimitReached)]
        [TestCase((PieceType)99, "e7", CommandRejection.UnknownPieceType)]
        [Category(TestCategory.Failure)]
        public void ValidateSummon_Invalid_IsRejected(
            PieceType type,
            string square,
            CommandRejection expected
        )
        {
            var rejection = ActionRules.ValidateSummon(
                StandardWithout(BlackPawnE),
                new ConstraintSpec(),
                PlayerColor.Black,
                type,
                Sq(square)
            );

            Assert.That(rejection, Is.EqualTo(expected));
        }

        [Test]
        [Category(TestCategory.Exception)]
        public void ValidateSummon_ForNoSide_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                ActionRules.ValidateSummon(
                    StandardWithout(BlackPawnE),
                    new ConstraintSpec(),
                    PlayerColor.None,
                    PieceType.Pawn,
                    Sq("e7")
                )
            );
        }

        [Test]
        [Category(TestCategory.Failure)]
        public void ValidateSummon_OffBoard_IsInvalidSquare()
        {
            var rejection = ActionRules.ValidateSummon(
                BoardState.CreateStandard(),
                new ConstraintSpec(),
                PlayerColor.Black,
                PieceType.Knight,
                SquareIndex.None
            );

            Assert.That(rejection, Is.EqualTo(CommandRejection.InvalidSquare));
        }

        [Test]
        [Category(TestCategory.Success)]
        public void HasAnyLegalSummon_FollowsEmptyHomeSquares()
        {
            var constraints = new ConstraintSpec();

            Assert.That(
                ActionRules.HasAnyLegalSummon(
                    BoardState.CreateStandard(),
                    constraints,
                    PlayerColor.Black
                ),
                Is.False
            );
            Assert.That(
                ActionRules.HasAnyLegalSummon(
                    StandardWithout(BlackPawnE),
                    constraints,
                    PlayerColor.Black
                ),
                Is.True
            );
            constraints = constraints with { HomeRanks = 3 };
            Assert.That(
                ActionRules.HasAnyLegalSummon(
                    BoardState.CreateStandard(),
                    constraints,
                    PlayerColor.Black
                ),
                Is.True
            );
        }

        [TestCase(BlackKing, WhiteRookA, CommandRejection.KingCannotBeSwapped)]
        [TestCase(BlackKnightB, WhiteKing, CommandRejection.KingCannotBeSwapped)]
        [TestCase(BlackKnightB, BlackRookA, CommandRejection.TheirPieceNotOpponents)]
        [TestCase(WhiteKnightB, BlackRookA, CommandRejection.MyPieceNotYours)]
        [TestCase(BlackRookA, WhiteQueen, CommandRejection.SwapBreaksOwnershipLimit)]
        [TestCase(BlackKnightB, UnusedPieceId, CommandRejection.PieceNotFound)]
        [Category(TestCategory.Failure)]
        public void ValidateSwap_Invalid_IsRejected(int mine, int theirs, CommandRejection expected)
        {
            var rejection = ActionRules.ValidateSwap(
                BoardState.CreateStandard(),
                new ConstraintSpec(),
                PlayerColor.Black,
                mine,
                theirs
            );

            Assert.That(rejection, Is.EqualTo(expected));
        }

        [Test]
        [Category(TestCategory.Success)]
        public void ValidateSwap_WithinOwnershipLimits_IsAllowed()
        {
            var rejection = ActionRules.ValidateSwap(
                BoardState.CreateStandard(),
                new ConstraintSpec(),
                PlayerColor.Black,
                BlackKnightB,
                WhiteRookA
            );

            Assert.That(rejection, Is.EqualTo(CommandRejection.None));
        }

        /// <summary>
        /// With only kings and one pawn each, the pawn swap is the only candidate.
        /// </summary>
        [Test]
        [Category(TestCategory.Success)]
        public void HasAnyLegalSwap_PawnForPawn_IsLegal()
        {
            var hasSwap = ActionRules.HasAnyLegalSwap(
                KingsAndPawns(),
                new ConstraintSpec(),
                PlayerColor.Black
            );

            Assert.That(hasSwap, Is.True);
        }
    }
}
