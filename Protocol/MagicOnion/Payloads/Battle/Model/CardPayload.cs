using MessagePack;

namespace UnoChessShared.Protocol.Payloads.Battle.Model
{
    /// <summary>
    /// A battle payload carrying a single card.
    /// </summary>
    [MessagePackObject]
    public sealed class CardPayload
    {
        [Key(0)]
        public int Id { get; set; }

        [Key(1)]
        public byte Kind { get; set; }

        /// <inheritdoc cref="BattleDomain.Model.Card.Value"/>
        [Key(2)]
        public int Value { get; set; }
    }
}
