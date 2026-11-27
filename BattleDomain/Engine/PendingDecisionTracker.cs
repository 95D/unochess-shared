using UnoChessShared.BattleDomain.Enums;
using UnoChessShared.BattleDomain.Event;

namespace UnoChessShared.BattleDomain.Engine
{
    /// <summary>
    /// A client-side follower that derives the engine's <see cref="PendingDecision"/> from the event stream alone.
    /// Applying an event returns the next tracker and leaves this one as it was.
    /// </summary>
    public sealed record PendingDecisionTracker
    {
        private PlayerColor TurnPlayer { get; init; }

        public PendingDecision Current { get; private init; }

        /// <summary>
        /// Returns the tracker that follows e; the result must be kept, as this tracker does not change.
        /// </summary>
        public PendingDecisionTracker Apply(GameEvent e) =>
            e switch
            {
                TurnStartedEvent started => this with
                {
                    TurnPlayer = started.Player,
                    Current = null,
                },
                BudgetGrantedEvent granted => this with
                {
                    Current = PendingDecision.ForAction(granted.Seq, granted.Player),
                },
                PromotionPendingEvent pending => this with
                {
                    Current = PendingDecision.ForPromotion(
                        pending.Seq,
                        pending.Player,
                        pending.PawnId
                    ),
                },
                ActionAppliedEvent applied when applied.Kind == ActionKind.Promotion => this with
                {
                    Current = PendingDecision.ForAction(applied.Seq, TurnPlayer),
                },
                TurnEndedEvent _ => this with { Current = null },
                GameOverEvent _ => this with { Current = null },
                _ => this,
            };
    }
}
