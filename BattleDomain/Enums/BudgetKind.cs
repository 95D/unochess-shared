namespace UnoChessShared.BattleDomain.Enums
{
    /// <summary>
    /// A kind of action budget that a card grants for the current turn.
    /// </summary>
    public enum BudgetKind : byte
    {
        None = 0,
        Move = 1,
        Summon = 2,
        Swap = 3,
    }
}
