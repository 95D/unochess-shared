using System;
using System.Collections.Immutable;
using UnoChessShared.BattleDomain.Enums;
using UnoChessShared.BattleDomain.Model;
using UnoChessShared.Utility.Equality;

namespace UnoChessShared.BattleDomain.Event
{
    /// <summary>
    /// A battle event recording a Reverse.
    /// </summary>
    /// <param name="TargetTurnId">The turn whose card was inverted, or <see cref="GameStartedEvent.BeforeFirstTurn"/> when no card came before (the ops are then empty).</param>
    /// <param name="Ops">The inverse ops in application order.</param>
    public sealed record CardRevertedEvent(
        long Seq,
        int TurnId,
        PlayerColor Player,
        int TargetTurnId,
        RevertDirection Direction,
        ImmutableArray<BoardOp> Ops
    ) : GameEvent(Seq, TurnId)
    {
        public bool Equals(CardRevertedEvent other) =>
            base.Equals(other)
            && Player == other.Player
            && TargetTurnId == other.TargetTurnId
            && Direction == other.Direction
            && ImmutableContentEquality.AreEqual(Ops, other.Ops);

        public override int GetHashCode() =>
            HashCode.Combine(base.GetHashCode(), Player, TargetTurnId, Direction, Ops.Length);

        public override string ToString() =>
            $"[{Seq}] T{TurnId} CardReverted {Player} T{TargetTurnId} ({Direction}): {string.Join(", ", Ops)}";
    }
}
