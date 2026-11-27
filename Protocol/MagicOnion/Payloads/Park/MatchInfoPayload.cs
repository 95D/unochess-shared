using MessagePack;
using UnoChessShared.Protocol.Payloads.Battle.Model;

namespace UnoChessShared.Protocol.Payloads.Park
{
    /// <summary>
    /// A match made in the park, joined on the battle hub by MatchId.
    /// </summary>
    [MessagePackObject]
    public sealed class MatchInfoPayload
    {
        [Key(0)]
        public string MatchId { get; set; }

        [Key(1)]
        public string RuleSetId { get; set; }

        /// <summary>
        /// wire id: PlayerColorIndexTable
        /// </summary>
        [Key(2)]
        public byte MyColor { get; set; }

        [Key(3)]
        public string OpponentNickname { get; set; }

        /// <summary>
        /// The confirmed constraints of this match (base rules with any custom overrides applied).
        /// </summary>
        [Key(4)]
        public ConstraintsPayload Constraints { get; set; }
    }
}
