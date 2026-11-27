using UnoChessShared.BattleDomain.Enums;
using UnoChessShared.BattleDomain.Model;

namespace UnoChessShared.BattleDomain.Engine
{
    /// <summary>
    /// A decision the engine waits for and the server times, identified by the Seq of the event that opened it.
    /// </summary>
    public sealed record PendingDecision
    {
        private PendingDecision(long id, PlayerColor player, DecisionKind kind, int pawnId)
        {
            Id = id;
            Player = player;
            Kind = kind;
            PawnId = pawnId;
        }

        /// <summary>
        /// The Seq of the event that opened the wait: BudgetGranted, or the promotion's ActionApplied when the action wait
        /// resumes after a promotion; PromotionPending for a promotion. Ids only grow.
        /// </summary>
        public long Id { get; }

        /// <summary>
        /// Who decides: for a promotion, the pawn's owner (see <see cref="Command.PromoteCommand"/>).
        /// </summary>
        public PlayerColor Player { get; }

        public DecisionKind Kind { get; }

        /// <summary>
        /// The pawn awaiting promotion, or <see cref="PieceIds.None"/> for an action.
        /// </summary>
        public int PawnId { get; }

        internal static PendingDecision ForAction(long id, PlayerColor player) =>
            new PendingDecision(id, player, DecisionKind.Action, PieceIds.None);

        internal static PendingDecision ForPromotion(long id, PlayerColor owner, int pawnId) =>
            new PendingDecision(id, owner, DecisionKind.Promotion, pawnId);
    }
}
