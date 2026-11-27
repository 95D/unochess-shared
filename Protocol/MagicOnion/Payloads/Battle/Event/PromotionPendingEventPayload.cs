using MessagePack;

namespace UnoChessShared.Protocol.Payloads.Battle.Event
{
    /// <inheritdoc cref="BattleDomain.Event.PromotionPendingEvent"/>
    [MessagePackObject]
    public sealed class PromotionPendingEventPayload : GameEventPayload
    {
        /// <inheritdoc cref="BattleDomain.Event.PromotionPendingEvent.Player"/>
        [Key(2)]
        public byte Player { get; set; }

        [Key(3)]
        public int PawnId { get; set; }

        [Key(4)]
        public int Square { get; set; }
    }
}
