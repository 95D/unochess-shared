namespace UnoChessShared.BattleDomain.Enums
{
    /// <summary>
    /// A reason a battle ended.
    /// </summary>
    public enum GameOverReason : byte
    {
        /// <summary>
        /// A king was captured; its captor wins.
        /// </summary>
        KingCaptured = 0,

        /// <summary>
        /// A player resigned; the opponent wins.
        /// </summary>
        Resign = 1,

        /// <summary>
        /// A player left the match; an abort that ends in a draw.
        /// </summary>
        Abandoned = 2,

        /// <summary>
        /// No player could act any more (<see cref="Engine.BattleEngine.IsStalled"/>); an abort that ends in a draw.
        /// </summary>
        Stalled = 3,
    }
}
