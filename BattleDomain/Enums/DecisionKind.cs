namespace UnoChessShared.BattleDomain.Enums
{
    /// <summary>
    /// A kind of decision the engine waits for.
    /// </summary>
    public enum DecisionKind : byte
    {
        /// <summary>
        /// The turn's next action.
        /// </summary>
        Action = 0,

        /// <summary>
        /// The type a pawn promotes to.
        /// </summary>
        Promotion = 1,
    }
}
