namespace UnoChessShared.BattleDomain.Enums
{
    /// <summary>
    /// A player side; which side moves first is set by the rule set.
    /// </summary>
    public enum PlayerColor : byte
    {
        /// <summary>
        /// None: the winner of a draw and the default of fields that do not use one.
        /// </summary>
        None = 0,
        Black = 1,
        White = 2,
    }
}
