using System;
using System.Collections.Immutable;
using UnoChessShared.BattleDomain.Enums;
using UnoChessShared.BattleDomain.Model;
using UnoChessShared.Utility.Equality;

namespace UnoChessShared.BattleDomain.Engine
{
    /// <summary>
    /// A per-card log holding every board op one drawn card produced.
    /// Each change makes a new log, which the turn log then holds.
    /// </summary>
    public sealed record CardLog
    {
        internal CardLog(int turnId, Card card)
        {
            TurnId = turnId;
            Card = card;
        }

        public int TurnId { get; }

        public Card Card { get; }

        public ImmutableArray<BoardOp> RevertOps { get; internal init; } =
            ImmutableArray<BoardOp>.Empty;

        /// <summary>
        /// Ops of the actions taken with this card's budget, promotions included.
        /// </summary>
        public ImmutableArray<BoardOp> ActionOps { get; internal init; } =
            ImmutableArray<BoardOp>.Empty;

        public ImmutableArray<BoardOp> Ops => RevertOps.AddRange(ActionOps);

        /// <summary>
        /// The Reverse this card applied, even one with no previous card to invert; null for any other card.
        /// </summary>
        public RevertLog RevertLog { get; internal init; }

        public bool IsRevert => RevertLog != null;

        internal bool IsForward => !IsRevert || RevertLog.Direction == RevertDirection.Replay;

        public bool Equals(CardLog other) =>
            other != null
            && TurnId == other.TurnId
            && Equals(Card, other.Card)
            && Equals(RevertLog, other.RevertLog)
            && ImmutableContentEquality.AreEqual(RevertOps, other.RevertOps)
            && ImmutableContentEquality.AreEqual(ActionOps, other.ActionOps);

        public override int GetHashCode() =>
            HashCode.Combine(TurnId, Card, RevertLog, RevertOps.Length, ActionOps.Length);
    }
}
