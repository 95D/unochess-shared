using MessagePack;

namespace UnoChessShared.Protocol.Payloads.Battle.Event
{
    /// <summary>
    /// A base event of the server-to-client event log, ordered by a per-match sequence number, whose enum fields are byte wire ids (IndexTable).
    /// </summary>
    [Union(0, typeof(GameStartedEventPayload))]
    [Union(1, typeof(TurnStartedEventPayload))]
    [Union(2, typeof(CardDrawnEventPayload))]
    [Union(3, typeof(BudgetGrantedEventPayload))]
    [Union(4, typeof(ActionAppliedEventPayload))]
    [Union(5, typeof(CardRevertedEventPayload))]
    [Union(6, typeof(TurnEndedEventPayload))]
    [Union(7, typeof(GameOverEventPayload))]
    [Union(8, typeof(PromotionPendingEventPayload))]
    [MessagePackObject]
    public abstract class GameEventPayload
    {
        [Key(0)]
        public long Seq { get; set; }

        [Key(1)]
        public int TurnId { get; set; }
    }
}
