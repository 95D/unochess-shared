using UnoChessShared.BattleDomain.BoardSquare;

namespace UnoChessShared.BattleDomain.Tests.Support
{
    /// <summary>
    /// A catalog of the standard setup's piece ids (White 1-16, Black 17-32), with a square helper.
    /// </summary>
    internal static class TestBoard
    {
        public const int WhiteRookA = 1;
        public const int WhiteKnightB = 2;
        public const int WhiteBishopC = 3;
        public const int WhiteQueen = 4;
        public const int WhiteKing = 5;
        public const int WhitePawnA = 9;
        public const int WhitePawnE = 13;

        public const int BlackRookA = 17;
        public const int BlackKnightB = 18;
        public const int BlackQueen = 20;
        public const int BlackKing = 21;
        public const int BlackBishopF = 22;
        public const int BlackKnightG = 23;
        public const int BlackRookH = 24;
        public const int BlackPawnA = 25;
        public const int BlackPawnD = 28;
        public const int BlackPawnE = 29;
        public const int BlackPawnH = 32;

        /// <summary>
        /// The first id the standard setup leaves free.
        /// </summary>
        public const int UnusedPieceId = 33;

        public static int Sq(string algebraic) => SquareIndex.FromAlgebraic(algebraic);
    }
}
