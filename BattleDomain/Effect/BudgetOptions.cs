namespace UnoChessShared.BattleDomain.Effect
{
    /// <summary>
    /// A set of rule options that shape how a granted budget may be spent.
    /// </summary>
    internal readonly struct BudgetOptions
    {
        public BudgetOptions(bool isUniquePerPiece, bool isBudgetOptional)
        {
            IsUniquePerPiece = isUniquePerPiece;
            IsBudgetOptional = isBudgetOptional;
        }

        public bool IsUniquePerPiece { get; }
        public bool IsBudgetOptional { get; }
    }
}
