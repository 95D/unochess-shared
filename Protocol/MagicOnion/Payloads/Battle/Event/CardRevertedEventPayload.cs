using System.Collections.Generic;
using MessagePack;
using UnoChessShared.Protocol.Payloads.Battle.Model;

namespace UnoChessShared.Protocol.Payloads.Battle.Event
{
    /// <summary>
    /// A game event carrying the board ops with which a Reverse inverted the previous card, as a rewind or a replay.
    /// </summary>
    [MessagePackObject]
    public sealed class CardRevertedEventPayload : GameEventPayload
    {
        [Key(2)]
        public byte Player { get; set; }

        [Key(3)]
        public int TargetTurnId { get; set; }

        [Key(4)]
        public byte Direction { get; set; }

        [Key(5)]
        public List<BoardOpPayload> Ops { get; set; }
    }
}
