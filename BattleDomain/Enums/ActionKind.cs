namespace UnoChessShared.BattleDomain.Enums
{
    /// <summary>
    /// A kind of player action applied during a turn.
    /// </summary>
    public enum ActionKind : byte
    {
        Move = 0,
        Summon = 1,
        Swap = 2,

        /// <summary>
        /// The type choice for a pawn that reached its promotion rank; it spends no budget.
        /// </summary>
        Promotion = 3,
    }
}
