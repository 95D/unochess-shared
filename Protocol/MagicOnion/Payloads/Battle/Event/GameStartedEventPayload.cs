using System.Collections.Generic;
using MessagePack;
using UnoChessShared.Protocol.Payloads.Battle.Model;

namespace UnoChessShared.Protocol.Payloads.Battle.Event
{
    /// <summary>
    /// A game event carrying the initial match setup, including pieces, deck size and board constraints.
    /// </summary>
    [MessagePackObject]
    public sealed class GameStartedEventPayload : GameEventPayload
    {
        [Key(2)]
        public string RuleSetId { get; set; }

        [Key(3)]
        public byte FirstPlayer { get; set; }

        [Key(4)]
        public List<PieceSnapshotPayload> Pieces { get; set; }

        [Key(5)]
        public int DeckCount { get; set; }

        /// <inheritdoc cref="BattleDomain.Event.GameStartedEvent.Constraints"/>
        [Key(6)]
        public ConstraintsPayload Constraints { get; set; }
    }
}
