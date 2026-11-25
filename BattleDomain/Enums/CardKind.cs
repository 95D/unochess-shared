namespace UnoChessShared.BattleDomain.Enums
{
    /// <summary>
    /// A kind of card in the UnoChess deck.
    /// </summary>
    public enum CardKind : byte
    {
        Number = 0,
        Draw2 = 1,
        Draw4 = 2,
        Reverse = 3,
        Wild = 4,
        Skip = 5,
    }
}
