using MessagePack;

namespace UnoChessShared.Protocol.Payloads.Battle.Event
{
    /// <summary>
    /// A game event marking the start of a player's turn.
    /// </summary>
    [MessagePackObject]
    public sealed class TurnStartedEventPayload : GameEventPayload
    {
        [Key(2)]
        public byte Player { get; set; }
    }
}
