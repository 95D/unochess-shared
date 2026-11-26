namespace UnoChessShared.BattleDomain.Enums
{
    /// <summary>
    /// A reason a turn ended.
    /// </summary>
    public enum TurnEndReason : byte
    {
        Manual = 0,
        BudgetExhausted = 1,
        NoLegalAction = 2,
        InstantEffect = 3,
        Timeout = 4,
    }
}
