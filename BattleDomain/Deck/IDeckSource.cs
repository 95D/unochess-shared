using UnoChessShared.BattleDomain.Model;

namespace UnoChessShared.BattleDomain.Deck
{
    /// <summary>
    /// A card source the battle engine draws from and discards to during one match.
    /// </summary>
    public interface IDeckSource
    {
        int Remaining { get; }
        int TotalCount { get; }
        Card Draw();

        /// <summary>
        /// Takes back a card once its effects have resolved, before the turn's actions.
        /// </summary>
        void Discard(Card card);
    }
}
