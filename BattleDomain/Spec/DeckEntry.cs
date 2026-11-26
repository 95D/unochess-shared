using UnoChessShared.BattleDomain.Enums;

namespace UnoChessShared.BattleDomain.Spec
{
    /// <summary>
    /// A rule data entry of a deck.
    /// </summary>
    /// <param name="Value">See <see cref="Model.Card.Value"/>.</param>
    /// <param name="Count">How many copies of this card face the deck holds.</param>
    public sealed record DeckEntry(CardKind Kind, int Value, int Count = 1)
    {
        /// <summary>
        /// The most specific card key ("Number3", "Draw2", ...), derived from Kind and Value.
        /// </summary>
        public string Key => CardKeys.For(Kind, Value);
    }
}
