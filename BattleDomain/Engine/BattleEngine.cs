using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using UnoChessShared.BattleDomain.Command;
using UnoChessShared.BattleDomain.Deck;
using UnoChessShared.BattleDomain.Enums;
using UnoChessShared.BattleDomain.Event;
using UnoChessShared.BattleDomain.Model;
using UnoChessShared.BattleDomain.Rule;
using UnoChessShared.BattleDomain.Spec;

namespace UnoChessShared.BattleDomain.Engine
{
    /// <summary>
    /// A server-authoritative battle rules engine and the Aggregate Root of a battle.
    /// It guards every call and decides which processor runs; the turn and action processors do the work on the shared session.
    /// </summary>
    public sealed class BattleEngine
    {
        private readonly BattleSession _session;
        private readonly ITurnProcessor _turns;
        private readonly IActionProcessor _actions;

        /// <summary>
        /// Creates an engine for a match that has not begun: validates the rules and has the factory deal their deck.
        /// Call <see cref="Begin"/> next; every other state-changing call before it faults the engine.
        /// </summary>
        /// <param name="rules">Validated before the deck is made; an invalid rule set throws <see cref="ArgumentException"/>.</param>
        /// <param name="deckFactory">Usually a <see cref="DeckFactory"/>, whose seed makes the match reproducible.</param>
        public static BattleEngine Create(RuleSet rules, IDeckFactory deckFactory)
        {
            if (deckFactory == null)
                throw new ArgumentNullException(nameof(deckFactory));
            var errors = RuleSetValidator.Validate(rules);
            if (errors.Count > 0)
                throw new ArgumentException("Invalid RuleSet: " + string.Join(" / ", errors));
            var deck = deckFactory.Create(rules.Deck)
                ?? throw new InvalidOperationException("The deck factory returned no deck.");
            var session = new BattleSession(rules, deck);
            return new BattleEngine(
                session,
                new TurnProcessor(session),
                new ActionProcessor(session)
            );
        }

        internal BattleEngine(BattleSession session, ITurnProcessor turns, IActionProcessor actions)
        {
            _session = session;
            _turns = turns;
            _actions = actions;
        }

        public RuleSet Rules => _session.Rules;

        public BoardState Board => _session.Board;

        public TurnContext Turn => _session.Turn;

        public IReadOnlyList<TurnLog> TurnLogs => _session.History.TurnLogs;

        public bool IsStarted { get; private set; }

        public bool IsOver => _session.IsOver;

        public PlayerColor Winner => _session.Winner;

        public bool IsDraw => IsOver && Winner == PlayerColor.None;

        public bool IsStalled => _session.IsStalled;

        public PendingDecision PendingDecision => _session.Turn?.PendingDecision;

        public long LastSeq => _session.Events.LastSeq;

        public bool IsFaulted { get; private set; }

        /// <summary>
        /// Begins the match: announces it and plays up to the first turn that awaits a command,
        /// or until it stalls when no turn ever does (check <see cref="IsStalled"/>). A second call faults the engine.
        /// </summary>
        /// <returns>The events of the start: GameStarted through the budget of the first turn that awaits a command.</returns>
        public EngineResult Begin() => RunOrFault(BeginCore);

        public EngineResult Execute(PlayerColor player, BattleCommand command)
        {
            RequirePlayer(player, nameof(player));
            return RunOrFault(() => ExecuteCore(player, command));
        }

        public EngineResult TimeOut(long decisionId) => RunOrFault(() => TimeOutCore(decisionId));

        public EngineResult Abort(GameOverReason reason)
        {
            RequireDefined(reason, nameof(reason));
            var isAbortReason =
                reason == GameOverReason.Abandoned || reason == GameOverReason.Stalled;
            if (!isAbortReason)
                throw new ArgumentException(
                    "Only a reason outside the board ends a match by abort.",
                    nameof(reason)
                );
            var isAbortOfUnstalledEngine =
                IsStarted && reason == GameOverReason.Stalled && !IsOver && !IsStalled;
            if (isAbortOfUnstalledEngine)
                throw new InvalidOperationException("Stalled ends only a stalled engine.");
            return RunOrFault(() => AbortCore(reason));
        }

        public IReadOnlyList<MoveCandidate> GetLegalMoves(int pieceId)
        {
            var isMoveAwaited =
                Turn?.Phase == TurnPhase.AwaitAction && Turn.Budget == BudgetKind.Move;
            if (!isMoveAwaited)
                return Array.Empty<MoveCandidate>();
            return ActionRules.GetLegalMoves(_session.CurrentMoveContext, pieceId);
        }

        public bool HasAnyLegalAction() => _session.HasAnyLegalAction();

        private CommandRejection BeginCore()
        {
            if (IsStarted)
                throw new InvalidOperationException("The match has already begun.");
            IsStarted = true;
            _session.Events.Emit(seq => new GameStartedEvent(
                seq,
                Rules.Id,
                Rules.FirstPlayer,
                Board.BoardPieces.ToImmutableArray(),
                _session.Deck.TotalCount,
                Rules.Constraints
            ));
            _turns.RunTurnsFrom(Rules.FirstPlayer);
            return CommandRejection.None;
        }

        private CommandRejection ExecuteCore(PlayerColor player, BattleCommand command)
        {
            RequireStarted();
            if (IsOver)
                return CommandRejection.GameOver;

            if (command is ResignCommand)
            {
                _session.FinishGame(player.Opponent(), GameOverReason.Resign);
                return CommandRejection.None;
            }

            if (IsStalled)
                return CommandRejection.Stalled;
            if (Turn.Phase == TurnPhase.AwaitPromotion)
                return ExecuteDuringPromotion(player, command);
            if (command is PromoteCommand)
                return CommandRejection.NoPromotionPending;
            if (player != Turn.Player)
                return CommandRejection.NotYourTurn;
            if (command is EndTurnCommand)
                return _turns.EndTurnByCommand();

            var rejection = ApplyAction(command);
            if (rejection == CommandRejection.None)
                _turns.ContinueAfterAction();
            return rejection;
        }

        /// <summary>
        /// While a pawn waits for its promotion, only its owner's choice for that pawn is accepted.
        /// </summary>
        private CommandRejection ExecuteDuringPromotion(PlayerColor player, BattleCommand command)
        {
            if (command is not PromoteCommand promote)
                return CommandRejection.AwaitingPromotion;
            if (player != PendingDecision.Player)
                return CommandRejection.NotYourDecision;
            if (promote.PawnId != PendingDecision.PawnId)
                return CommandRejection.NoPromotionPending;
            if (!ChessRules.PromotionTypes.Contains(promote.Type))
                return CommandRejection.InvalidPromotionType;

            _actions.Promote(promote.Type);
            _turns.ContinueAfterAction();
            return CommandRejection.None;
        }

        private CommandRejection ApplyAction(BattleCommand command) =>
            command switch
            {
                MoveCommand move => _actions.Move(move),
                SummonCommand summon => _actions.Summon(summon),
                SwapCommand swap => _actions.Swap(swap),
                _ => CommandRejection.UnknownCommand,
            };

        private CommandRejection TimeOutCore(long decisionId)
        {
            RequireStarted();
            if (IsOver)
                return CommandRejection.GameOver;
            if (IsStalled)
                return CommandRejection.Stalled;
            if (PendingDecision.Id != decisionId)
                return CommandRejection.StaleDecision;

            if (PendingDecision.Kind == DecisionKind.Action)
            {
                _turns.EndTurnAndContinue(TurnEndReason.Timeout);
                return CommandRejection.None;
            }
            _actions.Promote(PieceType.Queen);
            _turns.ContinueAfterAction();
            return CommandRejection.None;
        }

        private CommandRejection AbortCore(GameOverReason reason)
        {
            RequireStarted();
            if (IsOver)
                return CommandRejection.GameOver;
            _session.FinishGame(PlayerColor.None, reason);
            return CommandRejection.None;
        }

        private void RequireStarted()
        {
            if (!IsStarted)
                throw new InvalidOperationException("The match has not begun; call Begin first.");
        }

        /// <summary>
        /// Rejects enum values outside the defined set (a bad cast at an adapter) before they reach the match state.
        /// </summary>
        private static void RequireDefined<TEnum>(TEnum value, string name)
            where TEnum : struct, Enum
        {
            if (!Enum.IsDefined(typeof(TEnum), value))
                throw new ArgumentOutOfRangeException(
                    name,
                    value,
                    $"Undefined {typeof(TEnum).Name}."
                );
        }

        private static void RequirePlayer(PlayerColor player, string name)
        {
            RequireDefined(player, name);
            if (player == PlayerColor.None)
                throw new ArgumentOutOfRangeException(name, player, "A command needs a side.");
        }

        /// <summary>
        /// Runs a state-changing call as one event batch: commits its events when it succeeds and checks a rejection left none.
        /// If it throws, the half-applied changes cannot be trusted: the pending events are dropped and the engine refuses every later call.
        /// </summary>
        private EngineResult RunOrFault(Func<CommandRejection> call)
        {
            if (IsFaulted)
                throw new InvalidOperationException(
                    "The engine faulted in an earlier call; discard this match."
                );
            try
            {
                _session.Events.RequireEmpty();
                var rejection = call();
                if (rejection == CommandRejection.None)
                    return EngineResult.Success(_session.Events.Flush());
                _session.Events.RequireEmpty();
                return EngineResult.Fail(rejection);
            }
            catch
            {
                _session.Events.Discard();
                IsFaulted = true;
                throw;
            }
        }
    }
}
