using UnoChessShared.BattleDomain.Spec;

namespace UnoChessShared.BattleDomain.Deck
{
    /// <summary>
    /// A factory port that turns a rule set's deck composition into the card source of one match.
    /// </summary>
    public interface IDeckFactory
    {
        IDeckSource Create(DeckSpec spec);
    }
}
