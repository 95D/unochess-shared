using System;
using UnoChessShared.BattleDomain.Effect;
using UnoChessShared.BattleDomain.Enums;
using UnoChessShared.BattleDomain.Event;
using UnoChessShared.BattleDomain.Model;
using UnoChessShared.BattleDomain.Rule;
using UnoChessShared.BattleDomain.Spec;

namespace UnoChessShared.BattleDomain.Engine
{
    /// <summary>
    /// A default <see cref="ITurnProcessor"/> that plays turns from the session's deck and rules
    /// and serves as the <see cref="IEffectContext"/> of the cards it resolves.
    /// </summary>
    internal sealed class TurnProcessor : ITurnProcessor, IEffectContext
    {
        private const int MaxAutoTurns = 1000;

        private readonly BattleSession _session;

        public TurnProcessor(BattleSession session)
        {
            _session = session;
        }

        /// <summary>
        /// Turns that end immediately, like 0 or Reverse, are passed automatically; no card effect can end the game.
        /// When no turn awaits an action within the limit, the session stalls.
        /// </summary>
        public void RunTurnsFrom(PlayerColor player)
        {
            var next = player;
            for (var guard = 0; guard < MaxAutoTurns; guard++)
            {
                BeginTurn(next);
                if (_session.Turn.Phase == TurnPhase.AwaitAction)
                    return;
                next = _session.Turn.Player.Opponent();
            }
            _session.MarkStalled();
        }

        public void ContinueAfterAction()
        {
            if (_session.Turn.Phase != TurnPhase.AwaitAction)
                return;
            if (_session.Turn.RemainingBudget <= 0)
                EndTurnAndContinue(TurnEndReason.BudgetExhausted);
            else if (!_session.HasAnyLegalAction())
                EndTurnAndContinue(TurnEndReason.NoLegalAction);
        }

        public void EndTurnAndContinue(TurnEndReason reason)
        {
            var player = _session.Turn.Player;
            _session.EndTurn(reason);
            RunTurnsFrom(player.Opponent());
        }

        public CommandRejection EndTurnByCommand()
        {
            if (!_session.Turn.IsBudgetOptional && _session.HasAnyLegalAction())
                return CommandRejection.BudgetNotSpent;
            EndTurnAndContinue(TurnEndReason.Manual);
            return CommandRejection.None;
        }

        void IEffectContext.GrantBudget(BudgetKind kind, int count, BudgetOptions options) =>
            _session.Turn = _session.Turn.GrantBudget(kind, count, options);

        void IEffectContext.RevertPreviousCard() => RevertPreviousCard();

        private void BeginTurn(PlayerColor player)
        {
            var enPassant = ComputeEnPassant();
            _session.History = _session.History.Begin(player);
            var turnId = _session.History.Current.TurnId;
            _session.Turn = new TurnContext(turnId, player, enPassant);
            _session.Events.Emit(seq => new TurnStartedEvent(seq, turnId, player));

            DrawAndResolveCard();
            AwaitActionOrEndTurn();
        }

        private void DrawAndResolveCard()
        {
            var card = DrawCard();
            ResolveCard(card);
            _session.Deck.Discard(card);
        }

        private Card DrawCard()
        {
            var card = _session.Deck.Draw();
            _session.History = _session.History.BeginCard(card);
            _session.Events.Emit(seq => new CardDrawnEvent(
                seq,
                _session.Turn.TurnId,
                _session.Turn.Player,
                card,
                _session.Deck.Remaining
            ));
            return card;
        }

        private void ResolveCard(Card card)
        {
            if (!CardKeys.TryResolve(_session.Rules.Cards, card, out var specs))
                throw new InvalidOperationException(
                    $"Card '{CardKeys.For(card)}' has no effects in RuleSet '{_session.Rules.Id}'."
                );
            foreach (var spec in specs)
                EffectFactory.Create(spec, card).Apply(this);
        }

        private void AwaitActionOrEndTurn()
        {
            var turn = _session.Turn;
            if (turn.Budget == BudgetKind.None || turn.RemainingBudget <= 0)
            {
                _session.EndTurn(TurnEndReason.InstantEffect);
                return;
            }

            var budgetSeq = _session.Events.Emit(seq => new BudgetGrantedEvent(
                seq,
                turn.TurnId,
                turn.Player,
                turn.Budget,
                turn.RemainingBudget,
                turn.IsUniquePerPiece,
                turn.IsBudgetOptional,
                turn.EnPassant
            ));
            if (!_session.HasLegalActionForBudget())
            {
                _session.EndTurn(TurnEndReason.NoLegalAction);
                return;
            }
            _session.Turn = turn.AwaitAction(budgetSeq);
        }

        /// <summary>
        /// Applies the Reverse ops that <see cref="BattleHistory.RecordRevert"/> records; with no previous card they are empty.
        /// </summary>
        private void RevertPreviousCard()
        {
            _session.History = _session.History.RecordRevert();
            var ops = _session.History.CurrentCard.RevertOps;
            _session.Board = _session.Board.ApplyAll(ops);
            _session.Turn = _session.Turn.ClearEnPassant();

            var revertLog = _session.History.CurrentCard.RevertLog;
            _session.Events.Emit(seq => new CardRevertedEvent(
                seq,
                _session.Turn.TurnId,
                _session.Turn.Player,
                revertLog.TargetTurnId,
                revertLog.Direction,
                ops
            ));
        }

        /// <summary>
        /// The en passant target the previous card's action ops left (<see cref="ChessRules.FindEnPassant"/>); ChessRules applies the rule set's toggle.
        /// </summary>
        private EnPassantInfo ComputeEnPassant()
        {
            var lastCard = _session.History.Current?.CardLog;
            if (lastCard == null)
                return EnPassantInfo.None;
            return ChessRules.FindEnPassant(_session.Board, lastCard.ActionOps);
        }
    }
}
