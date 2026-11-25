namespace UnoChessShared.BattleDomain.Enums
{
    /// <summary>
    /// A place a piece lives in the board state.
    /// </summary>
    public enum PieceChannel : byte
    {
        /// <summary>
        /// None: not in the board state, before a summon or the initial setup and after a summon is undone.
        /// </summary>
        None = 0,
        Board = 1,
        Captured = 2,
    }
}
