using System.Collections.Immutable;
using System.Linq;
using UnoChessShared.BattleDomain.Command;
using UnoChessShared.BattleDomain.Enums;
using UnoChessShared.BattleDomain.Event;
using UnoChessShared.BattleDomain.Model;
using UnoChessShared.BattleDomain.Rule;

namespace UnoChessShared.BattleDomain.Engine
{
    /// <summary>
    /// A default <see cref="IActionProcessor"/> that checks an action against the turn's budget and the rules,
    /// then applies its ops to the board, the current card's log and the events.
    /// </summary>
    internal sealed class ActionProcessor : IActionProcessor
    {
        private readonly BattleSession _session;

        public ActionProcessor(BattleSession session)
        {
            _session = session;
        }

        public CommandRejection Move(MoveCommand command)
        {
            if (_session.Turn.Budget != BudgetKind.Move)
                return CommandRejection.CardDisallowsMove;
            var rejection = ActionRules.ValidateMove(
                _session.CurrentMoveContext,
                command.PieceId,
                command.To,
                out var move
            );
            if (rejection != CommandRejection.None)
                return rejection;

            var piece = _session.Board.GetById(command.PieceId);
            var ops = ActionRules.BuildMoveOps(_session.Board, piece, move);
            var isKingCaptured = ops.Any(op =>
                op.Type == BoardOpType.Remove && op.Before.Type == PieceType.King
            );

            SpendAndApplyAction(ActionKind.Move, ops);
            foreach (var pieceId in ActionRules.MovedPieceIds(ops))
                _session.Turn = _session.Turn.MarkMoved(pieceId);

            if (isKingCaptured)
                _session.FinishGame(_session.Turn.Player, GameOverReason.KingCaptured);
            else
                AwaitPromotionIfAny(ops);
            return CommandRejection.None;
        }

        public CommandRejection Summon(SummonCommand command)
        {
            if (_session.Turn.Budget != BudgetKind.Summon)
                return CommandRejection.CardDisallowsSummon;
            var rejection = ActionRules.ValidateSummon(
                _session.Board,
                _session.Rules.Constraints,
                _session.Turn.Player,
                command.Type,
                command.Square
            );
            if (rejection != CommandRejection.None)
                return rejection;

            var ops = ActionRules.BuildSummonOps(
                _session.Board.NextPieceId,
                command.Type,
                _session.Turn.Player,
                command.Square
            );
            SpendAndApplyAction(ActionKind.Summon, ops);
            return CommandRejection.None;
        }

        public CommandRejection Swap(SwapCommand command)
        {
            if (_session.Turn.Budget != BudgetKind.Swap)
                return CommandRejection.CardDisallowsSwap;
            var rejection = ActionRules.ValidateSwap(
                _session.Board,
                _session.Rules.Constraints,
                _session.Turn.Player,
                command.MyPieceId,
                command.TheirPieceId
            );
            if (rejection != CommandRejection.None)
                return rejection;

            var ops = ActionRules.BuildSwapOps(
                _session.Board.GetById(command.MyPieceId),
                _session.Board.GetById(command.TheirPieceId)
            );
            SpendAndApplyAction(ActionKind.Swap, ops);
            AwaitPromotionIfAny(ops);
            return CommandRejection.None;
        }

        /// <summary>
        /// Promotes the pending pawn; its ops join the current card, so a Reverse of this card undoes the promotion too.
        /// The action wait then reopens under the promotion's ActionApplied Seq, so a timer of the earlier wait stays stale.
        /// </summary>
        public void Promote(PieceType type)
        {
            var decision = _session.Turn.PendingDecision;
            var pawn = _session.Board.GetById(decision.PawnId);
            var ops = ActionRules.BuildPromotionOps(pawn, type);
            var promotionSeq = ApplyActionOps(ActionKind.Promotion, decision.Player, ops);
            _session.Turn = _session.Turn.AwaitAction(promotionSeq);
        }

        private void SpendAndApplyAction(ActionKind kind, ImmutableArray<BoardOp> ops)
        {
            _session.Turn = _session.Turn.SpendAction();
            ApplyActionOps(kind, _session.Turn.Player, ops);
        }

        /// <summary>
        /// Applies an action's ops to the board and to the current card's log, then announces them; returns the event's Seq.
        /// </summary>
        private long ApplyActionOps(ActionKind kind, PlayerColor actor, ImmutableArray<BoardOp> ops)
        {
            _session.Board = _session.Board.ApplyAll(ops);
            _session.History = _session.History.AddActionOps(ops);
            return _session.Events.Emit(seq => new ActionAppliedEvent(
                seq,
                _session.Turn.TurnId,
                actor,
                kind,
                ops,
                _session.Turn.RemainingBudget
            ));
        }

        /// <summary>
        /// Pauses the turn for the owner's promotion choice when the action left a pawn on its promotion rank.
        /// </summary>
        private void AwaitPromotionIfAny(ImmutableArray<BoardOp> ops)
        {
            var pawnId = ActionRules.FindPromotingPawn(_session.Board, ops);
            if (pawnId == PieceIds.None)
                return;
            var pawn = _session.Board.GetById(pawnId);
            var pendingSeq = _session.Events.Emit(seq => new PromotionPendingEvent(
                seq,
                _session.Turn.TurnId,
                pawn.Owner,
                pawn.Id,
                pawn.Square
            ));
            _session.Turn = _session.Turn.AwaitPromotion(pendingSeq, pawn.Owner, pawn.Id);
        }
    }
}
