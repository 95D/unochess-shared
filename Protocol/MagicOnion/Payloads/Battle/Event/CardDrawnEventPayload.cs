using MessagePack;
using UnoChessShared.Protocol.Payloads.Battle.Model;

namespace UnoChessShared.Protocol.Payloads.Battle.Event
{
    /// <summary>
    /// A game event recording a card drawn from the deck by a player.
    /// </summary>
    [MessagePackObject]
    public sealed class CardDrawnEventPayload : GameEventPayload
    {
        [Key(2)]
        public byte Player { get; set; }

        [Key(3)]
        public CardPayload Card { get; set; }

        [Key(4)]
        public int DeckRemaining { get; set; }
    }
}
