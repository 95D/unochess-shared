using UnoChessShared.BattleDomain.Deck;
using UnoChessShared.BattleDomain.Enums;
using UnoChessShared.BattleDomain.Event;
using UnoChessShared.BattleDomain.Model;
using UnoChessShared.BattleDomain.Rule;
using UnoChessShared.BattleDomain.Spec;

namespace UnoChessShared.BattleDomain.Engine
{
    /// <summary>
    /// A mutable state of one battle that the engine and its two processors share.
    /// Its board, turn and history change only by assigning the next state their own transitions return.
    /// </summary>
    internal sealed class BattleSession
    {
        public BattleSession(RuleSet rules, IDeckSource deck)
        {
            Rules = rules;
            Deck = deck;
        }

        public RuleSet Rules { get; }

        public IDeckSource Deck { get; }

        public GameEventBuffer Events { get; } = new GameEventBuffer();

        public BoardState Board { get; set; } = BoardState.CreateStandard();

        /// <summary>
        /// The current turn, or null before the first one begins.
        /// </summary>
        public TurnContext Turn { get; set; }

        public BattleHistory History { get; set; } = new BattleHistory();

        public bool IsOver { get; private set; }

        public PlayerColor Winner { get; private set; }

        public bool IsStalled { get; private set; }

        public MoveContext CurrentMoveContext =>
            new MoveContext(
                Board,
                Rules.Constraints,
                Turn.EnPassant,
                Turn.LockedPieceIds,
                Turn.Player
            );

        public bool HasAnyLegalAction() =>
            Turn?.Phase == TurnPhase.AwaitAction && HasLegalActionForBudget();

        public bool HasLegalActionForBudget() =>
            Turn.Budget switch
            {
                BudgetKind.Move => ActionRules.HasAnyLegalMove(CurrentMoveContext),
                BudgetKind.Summon => ActionRules.HasAnyLegalSummon(
                    Board,
                    Rules.Constraints,
                    Turn.Player
                ),
                BudgetKind.Swap => ActionRules.HasAnyLegalSwap(
                    Board,
                    Rules.Constraints,
                    Turn.Player
                ),
                _ => false,
            };

        public void EndTurn(TurnEndReason reason)
        {
            Turn = Turn.End();
            Events.Emit(seq => new TurnEndedEvent(seq, Turn.TurnId, Turn.Player, reason));
        }

        public void FinishGame(PlayerColor winner, GameOverReason reason)
        {
            IsOver = true;
            Winner = winner;
            Turn = Turn.End();
            Events.Emit(seq => new GameOverEvent(seq, Turn.TurnId, winner, reason));
        }

        public void MarkStalled() => IsStalled = true;
    }
}
