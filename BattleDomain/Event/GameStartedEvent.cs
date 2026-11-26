using System;
using System.Collections.Immutable;
using UnoChessShared.BattleDomain.Enums;
using UnoChessShared.BattleDomain.Model;
using UnoChessShared.BattleDomain.Spec;
using UnoChessShared.Utility.Equality;

namespace UnoChessShared.BattleDomain.Event
{
    /// <summary>
    /// A battle event carrying the rule set id, first player, initial pieces, deck size and board constraints of a new match.
    /// </summary>
    /// <param name="Constraints">The match's confirmed board constraints, overrides included, so the event log alone is enough to compute legal moves.</param>
    public sealed record GameStartedEvent(
        long Seq,
        string RuleSetId,
        PlayerColor FirstPlayer,
        ImmutableArray<PieceSnapshot> Pieces,
        int DeckCount,
        ConstraintSpec Constraints
    ) : GameEvent(Seq, BeforeFirstTurn)
    {
        /// <summary>
        /// The turn id of events before the first turn; turn ids start at 1.
        /// </summary>
        public const int BeforeFirstTurn = 0;

        public bool Equals(GameStartedEvent other) =>
            base.Equals(other)
            && RuleSetId == other.RuleSetId
            && FirstPlayer == other.FirstPlayer
            && DeckCount == other.DeckCount
            && Equals(Constraints, other.Constraints)
            && ImmutableContentEquality.AreEqual(Pieces, other.Pieces);

        public override int GetHashCode() =>
            HashCode.Combine(base.GetHashCode(), RuleSetId, FirstPlayer, DeckCount, Pieces.Length);

        public override string ToString() =>
            $"[{Seq}] T{TurnId} GameStarted {FirstPlayer} ({RuleSetId}, {DeckCount} cards)";
    }
}
