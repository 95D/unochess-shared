using UnoChessShared.BattleDomain.Enums;

namespace UnoChessShared.BattleDomain.Event
{
    /// <summary>
    /// A battle event announcing a pawn on its promotion rank that waits for its owner's choice; its Seq is the decision id.
    /// </summary>
    /// <param name="Player">The pawn's owner, who chooses (see <see cref="Command.PromoteCommand"/>).</param>
    public sealed record PromotionPendingEvent(
        long Seq,
        int TurnId,
        PlayerColor Player,
        int PawnId,
        int Square
    ) : GameEvent(Seq, TurnId)
    {
        public override string ToString() =>
            $"[{Seq}] T{TurnId} PromotionPending {Player} #{PawnId}";
    }
}
