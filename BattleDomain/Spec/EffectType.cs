namespace UnoChessShared.BattleDomain.Spec
{
    /// <summary>
    /// A kind of effect a card resolves into.
    /// </summary>
    public enum EffectType : byte
    {
        /// <summary>
        /// No type given; the rule set is invalid.
        /// </summary>
        None = 0,

        /// <summary>
        /// Does nothing, so the turn ends at once.
        /// </summary>
        NoOp = 1,

        /// <summary>
        /// Grants a move budget.
        /// </summary>
        GrantMoves = 2,

        /// <summary>
        /// Grants a summon budget.
        /// </summary>
        GrantSummons = 3,

        /// <summary>
        /// Grants a swap budget.
        /// </summary>
        GrantSwaps = 4,

        /// <summary>
        /// Reverts the board changes of the previous card.
        /// </summary>
        RevertPreviousCard = 5,
    }
}
