namespace UnoChessShared.BattleDomain.BoardSquare
{
    /// <summary>
    /// A pure encoding that maps board squares to integers 0-63 (rank * 8 + file).
    /// </summary>
    /// <remarks>
    /// rank 0 is White's back rank (rank 1 in chess notation) and rank 7 is Black's back rank (rank 8).
    /// It is the single source of truth for the encoding, used by the engine, the client and the protocol mapping.
    /// </remarks>
    public static class SquareIndex
    {
        public const int None = -1;
        public const int Size = 8;
        public const int Count = Size * Size;
        public const int FirstRank = 0;
        public const int LastRank = Size - 1;
        public const int FileA = 0;
        public const int FileB = 1;
        public const int FileC = 2;
        public const int FileD = 3;
        public const int FileE = 4;
        public const int FileF = 5;
        public const int FileG = 6;
        public const int FileH = 7;

        public static int File(int square) => square % Size;

        public static int Rank(int square) => square / Size;

        public static int Of(int file, int rank) => rank * Size + file;

        public static bool IsInBounds(int file, int rank) =>
            file >= 0 && file < Size && rank >= 0 && rank < Size;

        public static bool IsValid(int square) => square >= 0 && square < Count;

        /// <summary>
        /// 52 → "e7". Returns "-" for an invalid square.
        /// </summary>
        public static string ToAlgebraic(int square) =>
            IsValid(square) ? $"{(char)('a' + File(square))}{Rank(square) + 1}" : "-";

        /// <summary>
        /// "e7" → 52. Returns <see cref="None"/> for invalid text.
        /// </summary>
        public static int FromAlgebraic(string text)
        {
            if (text == null || text.Length != 2)
                return None;
            var file = text[0] - 'a';
            var rank = text[1] - '1';
            return IsInBounds(file, rank) ? Of(file, rank) : None;
        }
    }
}
