using UnoChessShared.BattleDomain.Enums;
using UnoChessShared.BattleDomain.Model;

namespace UnoChessShared.BattleDomain.Event
{
    /// <summary>
    /// A battle event announcing the card drawn this turn and the remaining deck size.
    /// </summary>
    public sealed record CardDrawnEvent(
        long Seq,
        int TurnId,
        PlayerColor Player,
        Card Card,
        int DeckRemaining
    ) : GameEvent(Seq, TurnId)
    {
        public override string ToString() => $"[{Seq}] T{TurnId} CardDrawn {Player} {Card}";
    }
}
