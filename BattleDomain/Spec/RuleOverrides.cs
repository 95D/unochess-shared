namespace UnoChessShared.BattleDomain.Spec
{
    /// <summary>
    /// A set of rule options a friendly match picks over its base rule set; a null option keeps the base value.
    /// </summary>
    /// <param name="IsBudgetOptional">Applies to every budget effect (moves, summons and swaps).</param>
    public sealed record RuleOverrides(
        bool? IsCastlingEnabled = null,
        bool? IsEnPassantEnabled = null,
        int? HomeRanks = null,
        bool? IsBudgetOptional = null
    );
}
