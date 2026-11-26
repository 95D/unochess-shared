using System;
using System.Collections.Immutable;
using UnoChessShared.BattleDomain.Enums;
using UnoChessShared.BattleDomain.Model;
using UnoChessShared.Utility.Equality;

namespace UnoChessShared.BattleDomain.Event
{
    /// <summary>
    /// A battle event recording one applied player action and its board ops in application order.
    /// </summary>
    /// <param name="RemainingBudget">The budget left in this turn; for a promotion the opponent chose, it is still the turn player's budget.</param>
    public sealed record ActionAppliedEvent(
        long Seq,
        int TurnId,
        PlayerColor Player,
        ActionKind Kind,
        ImmutableArray<BoardOp> Ops,
        int RemainingBudget
    ) : GameEvent(Seq, TurnId)
    {
        public bool Equals(ActionAppliedEvent other) =>
            base.Equals(other)
            && Player == other.Player
            && Kind == other.Kind
            && RemainingBudget == other.RemainingBudget
            && ImmutableContentEquality.AreEqual(Ops, other.Ops);

        public override int GetHashCode() =>
            HashCode.Combine(base.GetHashCode(), Player, Kind, RemainingBudget, Ops.Length);

        public override string ToString() =>
            $"[{Seq}] T{TurnId} ActionApplied {Player} {Kind}: {string.Join(", ", Ops)} (left {RemainingBudget})";
    }
}
