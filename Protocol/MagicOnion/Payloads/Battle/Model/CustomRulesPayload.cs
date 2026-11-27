using MessagePack;

namespace UnoChessShared.Protocol.Payloads.Battle.Model
{
    /// <summary>
    /// A whitelist of rule overrides an inviter picks for a friendly match, where null fields keep the server's base rules.
    /// </summary>
    [MessagePackObject]
    public sealed class CustomRulesPayload
    {
        [Key(0)]
        public bool? IsCastlingEnabled { get; set; }

        [Key(1)]
        public bool? IsEnPassantEnabled { get; set; }

        [Key(2)]
        public int? HomeRanks { get; set; }

        /// <inheritdoc cref="BattleDomain.Spec.RuleOverrides.IsBudgetOptional"/>
        [Key(3)]
        public bool? IsBudgetOptional { get; set; }
    }
}
