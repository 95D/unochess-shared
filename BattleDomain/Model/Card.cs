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

        public static Card CreateNumber(int value, int id = 0) =>
            new Card(id, CardKind.Number, value);

        public static Card CreateDraw2(int id = 0) => new Card(id, CardKind.Draw2, 0);

        public static Card CreateWild(int id = 0) => new Card(id, CardKind.Wild, 0);

        public static Card CreateSkip(int id = 0) => new Card(id, CardKind.Skip, 0);

        public static Card CreateReverse(int id = 0) => new Card(id, CardKind.Reverse, 0);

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
