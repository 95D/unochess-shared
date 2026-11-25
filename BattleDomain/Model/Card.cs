using UnoChessShared.BattleDomain.Enums;

namespace UnoChessShared.BattleDomain.Model
{
    /// <summary>
    /// An immutable card in the deck, identified by id, kind and number value.
    /// </summary>
    /// <param name="Value">Value of a number card (0-9). 0 for any other card.</param>
    public sealed record Card(int Id, CardKind Kind, int Value)
    {
        public const int MinNumberValue = 0;
        public const int MaxNumberValue = 9;

        public override string ToString() =>
            Kind switch
            {
                CardKind.Number => Value.ToString(),
                CardKind.Draw2 => "+2",
                CardKind.Draw4 => "+4",
                _ => Kind.ToString(),
            };
    }
}
