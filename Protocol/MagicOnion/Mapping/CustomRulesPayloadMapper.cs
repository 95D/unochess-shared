using UnoChessShared.BattleDomain.Spec;
using UnoChessShared.Protocol.Payloads.Battle.Model;

namespace UnoChessShared.Protocol.Mapping
{
    /// <summary>
    /// A pure mapper from <see cref="CustomRulesPayload"/> to <see cref="RuleOverrides"/>.
    /// </summary>
    public static class CustomRulesPayloadMapper
    {
        public static RuleOverrides ToDomain(CustomRulesPayload custom) =>
            custom == null
                ? null
                : new RuleOverrides(
                    custom.IsCastlingEnabled,
                    custom.IsEnPassantEnabled,
                    custom.HomeRanks,
                    custom.IsBudgetOptional
                );
    }
}
