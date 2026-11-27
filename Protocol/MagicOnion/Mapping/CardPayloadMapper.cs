using System;
using UnoChessShared.BattleDomain.Model;
using UnoChessShared.Protocol.Mapping.IndexTables;
using UnoChessShared.Protocol.Payloads.Battle.Model;

namespace UnoChessShared.Protocol.Mapping
{
    /// <summary>
    /// A pure mapper between <see cref="Card"/> and <see cref="CardPayload"/>.
    /// </summary>
    public static class CardPayloadMapper
    {
        public static CardPayload ToWire(Card card)
        {
            if (card == null)
                throw new ArgumentNullException(nameof(card));
            return new CardPayload
            {
                Id = card.Id,
                Kind = CardKindIndexTable.ToWire(card.Kind),
                Value = card.Value,
            };
        }

        public static Card ToDomain(CardPayload card)
        {
            if (card == null)
                throw new ArgumentNullException(nameof(card));
            return new Card(card.Id, CardKindIndexTable.ToDomain(card.Kind), card.Value);
        }
    }
}
