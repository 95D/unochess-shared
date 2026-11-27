using MessagePack;

namespace UnoChessShared.Protocol.Payloads.Battle.Event
{
    /// <summary>
    /// A game event marking the end of a player's turn with its reason.
    /// </summary>
    [MessagePackObject]
    public sealed class TurnEndedEventPayload : GameEventPayload
    {
        [Key(2)]
        public byte Player { get; set; }

        [Key(3)]
        public byte Reason { get; set; }
    }
}
