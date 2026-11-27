using System.Collections.Generic;
using MessagePack;
using UnoChessShared.Protocol.Payloads.Battle.Model;

namespace UnoChessShared.Protocol.Payloads.Battle.Event
{
    /// <summary>
    /// A game event carrying the board ops produced by a single player action.
    /// </summary>
    [MessagePackObject]
    public sealed class ActionAppliedEventPayload : GameEventPayload
    {
        [Key(2)]
        public byte Player { get; set; }

        [Key(3)]
        public byte Kind { get; set; }

        [Key(4)]
        public List<BoardOpPayload> Ops { get; set; }

        [Key(5)]
        public int RemainingBudget { get; set; }
    }
}
