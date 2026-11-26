using System.Linq;
using NUnit.Framework;
using UnoChessShared.BattleDomain.Enums;
using UnoChessShared.BattleDomain.Model;
using UnoChessShared.BattleDomain.Rule;
using UnoChessShared.BattleDomain.Spec;
using UnoChessShared.BattleDomain.Tests.Support;
using static UnoChessShared.BattleDomain.Tests.Support.TestBoard;

namespace UnoChessShared.BattleDomain.Tests.Rule
{
    /// <summary>
    /// A unit test for <see cref="ChessRules"/>.
    /// </summary>
    [TestFixture]
    [Category(TestCategory.Success)]
    public sealed class ChessRulesTests
    {
        /// <summary>
        /// A catalog of piece ids for the hand-built boards of this suite; standard-setup ids come from TestBoard.
        /// </summary>
        private static class Custom
        {
            public const int WhiteKing = 1;
            public const int BlackKing = 2;
            public const int RookA = 3;
            public const int RookH = 4;
            public const int KnightB = 5;
            public const int Pawn = 10;
            public const int Ally = 11;
            public const int Enemy = 20;
        }

        private static PieceSnapshot WhiteKingAt(string square, bool hasMoved = false) =>
            new PieceSnapshot(
                Custom.WhiteKing,
                PieceType.King,
                PlayerColor.White,
                Sq(square),
                hasMoved
            );

        private static PieceSnapshot BlackKingAt(string square) =>
            new PieceSnapshot(
                Custom.BlackKing,
                PieceType.King,
                PlayerColor.Black,
                Sq(square),
                false
            );

        private static MoveCandidate[] MovesOf(
            BoardState board,
            int pieceId,
            EnPassantInfo enPassant = null
        ) =>
            ChessRules
                .GetMoveTargets(
                    board,
                    board.GetById(pieceId),
                    new ConstraintSpec(),
                    enPassant ?? EnPassantInfo.None
                )
                .ToArray();

        private static int[] TargetsOf(MoveCandidate[] moves) => moves.Select(m => m.To).ToArray();

        [Test]
        public void MovedPawnOnStartRank_AdvancesOneSquare()
        {
            var board = BoardState.FromPieces(
                new[]
                {
                    WhiteKingAt("a1"),
                    BlackKingAt("h8"),
                    new PieceSnapshot(
                        Custom.Pawn,
                        PieceType.Pawn,
                        PlayerColor.White,
                        Sq("e2"),
                        true
                    ),
                }
            );

            Assert.That(TargetsOf(MovesOf(board, Custom.Pawn)), Is.EqualTo(new[] { Sq("e3") }));
        }

        [Test]
        public void PawnOnStartRank_AdvancesOneOrTwoSquares()
        {
            var moves = MovesOf(BoardState.CreateStandard(), WhitePawnE);

            Assert.That(TargetsOf(moves), Is.EquivalentTo(new[] { Sq("e3"), Sq("e4") }));
        }

        [Test]
        public void PawnOffStartRank_AdvancesOneSquare()
        {
            var board = BoardState.FromPieces(
                new[]
                {
                    WhiteKingAt("a1"),
                    BlackKingAt("h8"),
                    new PieceSnapshot(
                        Custom.Pawn,
                        PieceType.Pawn,
                        PlayerColor.White,
                        Sq("e3"),
                        false
                    ),
                }
            );

            Assert.That(
                TargetsOf(MovesOf(board, Custom.Pawn)),
                Is.EquivalentTo(new[] { Sq("e4") })
            );
        }

        [Test]
        public void BlockedPawn_HasNoAdvance()
        {
            var board = BoardState.FromPieces(
                new[]
                {
                    WhiteKingAt("a1"),
                    BlackKingAt("h8"),
                    new PieceSnapshot(
                        Custom.Pawn,
                        PieceType.Pawn,
                        PlayerColor.White,
                        Sq("e2"),
                        false
                    ),
                    new PieceSnapshot(
                        Custom.Enemy,
                        PieceType.Knight,
                        PlayerColor.Black,
                        Sq("e3"),
                        true
                    ),
                }
            );

            Assert.That(MovesOf(board, Custom.Pawn), Is.Empty);
        }

        [Test]
        public void PawnOnLastStep_AdvanceIsPromotion()
        {
            var board = BoardState.FromPieces(
                new[]
                {
                    WhiteKingAt("a1"),
                    BlackKingAt("h8"),
                    new PieceSnapshot(
                        Custom.Pawn,
                        PieceType.Pawn,
                        PlayerColor.White,
                        Sq("e7"),
                        true
                    ),
                }
            );

            var move = MovesOf(board, Custom.Pawn).Single();

            Assert.That(move.To, Is.EqualTo(Sq("e8")));
            Assert.That(move.IsPromotion, Is.True);
        }

        [Test]
        public void Pawn_CapturesEnemyDiagonallyButNotOwnPiece()
        {
            var board = BoardState.FromPieces(
                new[]
                {
                    WhiteKingAt("a1"),
                    BlackKingAt("h8"),
                    new PieceSnapshot(
                        Custom.Pawn,
                        PieceType.Pawn,
                        PlayerColor.White,
                        Sq("e4"),
                        true
                    ),
                    new PieceSnapshot(
                        Custom.Enemy,
                        PieceType.Knight,
                        PlayerColor.Black,
                        Sq("d5"),
                        true
                    ),
                    new PieceSnapshot(
                        Custom.Ally,
                        PieceType.Knight,
                        PlayerColor.White,
                        Sq("f5"),
                        true
                    ),
                }
            );

            var capture = MovesOf(board, Custom.Pawn)
                .Single(m => m.CapturedPieceId != PieceIds.None);

            Assert.That(capture.To, Is.EqualTo(Sq("d5")));
            Assert.That(capture.CapturedPieceId, Is.EqualTo(Custom.Enemy));
        }

        [Test]
        public void EnPassantTarget_AddsCaptureOfTheSkippedPawn()
        {
            var board = BoardState.FromPieces(
                new[]
                {
                    WhiteKingAt("a1"),
                    BlackKingAt("h8"),
                    new PieceSnapshot(
                        Custom.Pawn,
                        PieceType.Pawn,
                        PlayerColor.White,
                        Sq("e5"),
                        true
                    ),
                    new PieceSnapshot(
                        Custom.Enemy,
                        PieceType.Pawn,
                        PlayerColor.Black,
                        Sq("d5"),
                        true
                    ),
                }
            );
            var enPassant = new EnPassantInfo(Sq("d6"), Custom.Enemy);

            var capture = MovesOf(board, Custom.Pawn, enPassant).Single(m => m.IsEnPassant);

            Assert.That(capture.To, Is.EqualTo(Sq("d6")));
            Assert.That(capture.CapturedPieceId, Is.EqualTo(Custom.Enemy));
        }

        [Test]
        public void EnPassantTarget_WithEnPassantDisabled_AddsNoCapture()
        {
            var board = BoardState.FromPieces(
                new[]
                {
                    WhiteKingAt("a1"),
                    BlackKingAt("h8"),
                    new PieceSnapshot(
                        Custom.Pawn,
                        PieceType.Pawn,
                        PlayerColor.White,
                        Sq("e5"),
                        true
                    ),
                    new PieceSnapshot(
                        Custom.Enemy,
                        PieceType.Pawn,
                        PlayerColor.Black,
                        Sq("d5"),
                        true
                    ),
                }
            );
            var enPassant = new EnPassantInfo(Sq("d6"), Custom.Enemy);
            var constraints = new ConstraintSpec { IsEnPassantEnabled = false };

            var moves = ChessRules.GetMoveTargets(
                board,
                board.GetById(Custom.Pawn),
                constraints,
                enPassant
            );

            Assert.That(moves.Any(m => m.IsEnPassant), Is.False);
        }

        [Test]
        public void EnPassantTargetWhosePawnIsNotBeside_AddsNoCapture()
        {
            var board = BoardState.FromPieces(
                new[]
                {
                    WhiteKingAt("a1"),
                    BlackKingAt("h8"),
                    new PieceSnapshot(
                        Custom.Pawn,
                        PieceType.Pawn,
                        PlayerColor.White,
                        Sq("d5"),
                        true
                    ),
                    new PieceSnapshot(
                        Custom.Enemy,
                        PieceType.Pawn,
                        PlayerColor.Black,
                        Sq("e7"),
                        false
                    ),
                }
            );
            var enPassant = new EnPassantInfo(Sq("e6"), Custom.Enemy);

            Assert.That(MovesOf(board, Custom.Pawn, enPassant).Any(m => m.IsEnPassant), Is.False);
        }

        [Test]
        public void EnPassantTargetWithoutEnemyPawn_AddsNoCapture()
        {
            var board = BoardState.FromPieces(
                new[]
                {
                    WhiteKingAt("a1"),
                    BlackKingAt("h8"),
                    new PieceSnapshot(
                        Custom.Pawn,
                        PieceType.Pawn,
                        PlayerColor.White,
                        Sq("e5"),
                        true
                    ),
                    new PieceSnapshot(
                        Custom.Enemy,
                        PieceType.Knight,
                        PlayerColor.Black,
                        Sq("d5"),
                        true
                    ),
                }
            );
            var enPassant = new EnPassantInfo(Sq("d6"), Custom.Enemy);

            Assert.That(MovesOf(board, Custom.Pawn, enPassant).Any(m => m.IsEnPassant), Is.False);
        }

        [Test]
        public void UnmovedKingAndRooks_CastleBothSides()
        {
            var board = BoardState.FromPieces(
                new[]
                {
                    WhiteKingAt("e1"),
                    BlackKingAt("h8"),
                    new PieceSnapshot(
                        Custom.RookA,
                        PieceType.Rook,
                        PlayerColor.White,
                        Sq("a1"),
                        false
                    ),
                    new PieceSnapshot(
                        Custom.RookH,
                        PieceType.Rook,
                        PlayerColor.White,
                        Sq("h1"),
                        false
                    ),
                }
            );

            var castles = MovesOf(board, Custom.WhiteKing).Where(m => m.IsCastling).ToArray();

            Assert.That(TargetsOf(castles), Is.EquivalentTo(new[] { Sq("c1"), Sq("g1") }));
            var kingside = castles.Single(m => m.To == Sq("g1"));
            Assert.That(kingside.CastlingRookId, Is.EqualTo(Custom.RookH));
            Assert.That(kingside.CastlingRookTo, Is.EqualTo(Sq("f1")));
            var queenside = castles.Single(m => m.To == Sq("c1"));
            Assert.That(queenside.CastlingRookId, Is.EqualTo(Custom.RookA));
            Assert.That(queenside.CastlingRookTo, Is.EqualTo(Sq("d1")));
        }

        [Test]
        public void Castling_PieceBetweenOrMovedRook_IsBlocked()
        {
            var board = BoardState.FromPieces(
                new[]
                {
                    WhiteKingAt("e1"),
                    BlackKingAt("h8"),
                    new PieceSnapshot(
                        Custom.RookA,
                        PieceType.Rook,
                        PlayerColor.White,
                        Sq("a1"),
                        false
                    ),
                    new PieceSnapshot(
                        Custom.KnightB,
                        PieceType.Knight,
                        PlayerColor.White,
                        Sq("b1"),
                        false
                    ),
                    new PieceSnapshot(
                        Custom.RookH,
                        PieceType.Rook,
                        PlayerColor.White,
                        Sq("h1"),
                        true
                    ),
                }
            );

            Assert.That(MovesOf(board, Custom.WhiteKing).Any(m => m.IsCastling), Is.False);
        }

        [Test]
        public void MovedKing_DoesNotCastle()
        {
            var board = BoardState.FromPieces(
                new[]
                {
                    WhiteKingAt("e1", hasMoved: true),
                    BlackKingAt("h8"),
                    new PieceSnapshot(
                        Custom.RookH,
                        PieceType.Rook,
                        PlayerColor.White,
                        Sq("h1"),
                        false
                    ),
                }
            );

            Assert.That(MovesOf(board, Custom.WhiteKing).Any(m => m.IsCastling), Is.False);
        }
    }
}
