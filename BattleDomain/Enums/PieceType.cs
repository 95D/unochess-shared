namespace UnoChessShared.BattleDomain.Enums
{
    /// <summary>
    /// A chess piece type.
    /// </summary>
    public enum PieceType : byte
    {
        /// <summary>
        /// None: the default of fields that do not use one; never valid for a piece on the board.
        /// </summary>
        None = 0,
        King = 1,
        Queen = 2,
        Rook = 3,
        Bishop = 4,
        Knight = 5,
        Pawn = 6,
    }
}
