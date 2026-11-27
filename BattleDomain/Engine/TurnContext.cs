using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using UnoChessShared.BattleDomain.Effect;
using UnoChessShared.BattleDomain.Enums;
using UnoChessShared.BattleDomain.Rule;
using UnoChessShared.Utility.Equality;

namespace UnoChessShared.BattleDomain.Engine
{
    /// <summary>
    /// A current-turn state that outside code can read and only the BattleEngine Aggregate changes.
    /// Each transition returns a new state; the phase transitions check the current phase first.
    /// </summary>
    public sealed record TurnContext
    {
        private ImmutableHashSet<int> MovedPieceIdSet { get; init; } = ImmutableHashSet<int>.Empty;

        internal TurnContext(int turnId, PlayerColor player, EnPassantInfo enPassant)
        {
            TurnId = turnId;
            Player = player;
            EnPassant = enPassant;
        }

        public int TurnId { get; }
        public PlayerColor Player { get; }
        public TurnPhase Phase { get; private init; }
        public BudgetKind Budget { get; private init; }
        public int RemainingBudget { get; private init; }

        public bool IsUniquePerPiece { get; private init; }

        public bool IsBudgetOptional { get; private init; }

        public PendingDecision PendingDecision { get; private init; }

        public IReadOnlyCollection<int> MovedPieceIds => MovedPieceIdSet;
        public EnPassantInfo EnPassant { get; private init; }

        internal IReadOnlyCollection<int> LockedPieceIds =>
            ActionRules.LockedPieceIds(IsUniquePerPiece, MovedPieceIdSet);

        internal TurnContext AwaitAction(long decisionId)
        {
            RequirePhase(TurnPhase.Resolving, TurnPhase.AwaitPromotion);
            return this with
            {
                Phase = TurnPhase.AwaitAction,
                PendingDecision = PendingDecision.ForAction(decisionId, Player),
            };
        }

        internal TurnContext AwaitPromotion(long decisionId, PlayerColor owner, int pawnId)
        {
            RequirePhase(TurnPhase.AwaitAction);
            return this with
            {
                Phase = TurnPhase.AwaitPromotion,
                PendingDecision = PendingDecision.ForPromotion(decisionId, owner, pawnId),
            };
        }

        internal TurnContext ClearEnPassant() => this with { EnPassant = EnPassantInfo.None };

        internal TurnContext End() => this with { Phase = TurnPhase.Ended, PendingDecision = null };

        internal TurnContext SpendAction()
        {
            RequirePhase(TurnPhase.AwaitAction);
            if (RemainingBudget <= 0)
                throw new InvalidOperationException("The budget has no action left.");
            return this with { RemainingBudget = RemainingBudget - 1 };
        }

        internal TurnContext MarkMoved(int pieceId) =>
            this with
            {
                MovedPieceIdSet = MovedPieceIdSet.Add(pieceId),
            };

        internal TurnContext GrantBudget(BudgetKind kind, int count, BudgetOptions options)
        {
            RequirePhase(TurnPhase.Resolving);
            return this with
            {
                Budget = kind,
                RemainingBudget = count,
                IsUniquePerPiece = options.IsUniquePerPiece,
                IsBudgetOptional = options.IsBudgetOptional,
            };
        }

        public bool Equals(TurnContext other) =>
            other != null
            && TurnId == other.TurnId
            && Player == other.Player
            && Phase == other.Phase
            && Budget == other.Budget
            && RemainingBudget == other.RemainingBudget
            && IsUniquePerPiece == other.IsUniquePerPiece
            && IsBudgetOptional == other.IsBudgetOptional
            && Equals(PendingDecision, other.PendingDecision)
            && Equals(EnPassant, other.EnPassant)
            && ImmutableContentEquality.AreEqual(MovedPieceIdSet, other.MovedPieceIdSet);

        public override int GetHashCode() =>
            HashCode.Combine(TurnId, Player, Phase, Budget, RemainingBudget, MovedPieceIdSet.Count);

        private void RequirePhase(params TurnPhase[] allowed)
        {
            if (Array.IndexOf(allowed, Phase) < 0)
                throw new InvalidOperationException(
                    $"The turn is {Phase}, not {string.Join(" or ", allowed)}."
                );
        }
    }
}
