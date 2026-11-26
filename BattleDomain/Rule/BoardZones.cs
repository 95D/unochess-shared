using System;
using UnoChessShared.BattleDomain.BoardSquare;
using UnoChessShared.BattleDomain.Enums;

namespace UnoChessShared.BattleDomain.Rule
{
    /// <summary>
    /// A set of per-side rank rules (back rank, pawn direction, home zone) that works on ranks only.
    /// </summary>
    public static class BoardZones
    {
        public static int BackRank(PlayerColor owner) =>
            owner switch
            {
                PlayerColor.White => SquareIndex.FirstRank,
                PlayerColor.Black => SquareIndex.LastRank,
                _ => throw NoSide(owner),
            };

        /// <summary>
        /// Pawn forward direction (+1 / -1 rank).
        /// </summary>
        public static int PawnDirection(PlayerColor owner) =>
            owner switch
            {
                PlayerColor.White => 1,
                PlayerColor.Black => -1,
                _ => throw NoSide(owner),
            };

        public static int PawnStartRank(PlayerColor owner) =>
            BackRank(owner) + PawnDirection(owner);

        public static int PromotionRank(PlayerColor owner) => BackRank(owner.Opponent());

        /// <summary>
        /// Whether the rank lies in the owner's home zone: the given number of ranks counted from its own back rank.
        /// </summary>
        public static bool IsHomeZoneRank(PlayerColor owner, int rank, int homeRanks) =>
            owner switch
            {
                PlayerColor.White => rank < homeRanks,
                PlayerColor.Black => rank >= SquareIndex.Size - homeRanks,
                _ => throw NoSide(owner),
            };

        private static ArgumentOutOfRangeException NoSide(PlayerColor owner) =>
            new ArgumentOutOfRangeException(nameof(owner), owner, "Only a side has ranks.");
    }
}
