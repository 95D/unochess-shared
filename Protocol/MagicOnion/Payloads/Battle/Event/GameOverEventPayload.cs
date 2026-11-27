using MessagePack;

namespace UnoChessShared.Protocol.Payloads.Battle.Event
{
    /// <summary>
    /// A game event announcing the winner and the reason the match ended.
    /// </summary>
    [MessagePackObject]
    public sealed class GameOverEventPayload : GameEventPayload
    {
        /// <summary>
        /// wire id: PlayerColorIndexTable; None (0) means a draw.
        /// </summary>
        [Key(2)]
        public byte Winner { get; set; }

        [Key(3)]
        public byte Reason { get; set; }
    }
}
