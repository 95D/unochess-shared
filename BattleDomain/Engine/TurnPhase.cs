namespace UnoChessShared.BattleDomain.Engine
{
    /// <summary>
    /// A step within one turn.
    /// </summary>
    public enum TurnPhase : byte
    {
        /// <summary>
        /// Resolving the turn's card.
        /// </summary>
        Resolving = 0,

        /// <summary>
        /// Awaiting the turn player's commands.
        /// </summary>
        AwaitAction = 1,
        AwaitPromotion = 2,
        Ended = 3,
    }
}
