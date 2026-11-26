using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using UnoChessShared.BattleDomain.Enums;
using UnoChessShared.BattleDomain.Event;
using UnoChessShared.BattleDomain.Model;
using UnoChessShared.Utility.Equality;

namespace UnoChessShared.BattleDomain.Engine
{
    /// <summary>
    /// An append-only history of a match's turn logs and card logs that numbers turns by position and records each Reverse.
    /// Each change returns a new history and leaves this one as it was.
    /// </summary>
    internal sealed record BattleHistory
    {
        private ImmutableList<TurnLog> Logs { get; init; } = ImmutableList<TurnLog>.Empty;

        public IReadOnlyList<TurnLog> TurnLogs => Logs;

        public TurnLog Current => Logs.IsEmpty ? null : Logs[Logs.Count - 1];

        public CardLog CurrentCard => Current.CardLog;

        public BattleHistory Begin(PlayerColor player) =>
            this with
            {
                Logs = Logs.Add(new TurnLog(Logs.Count + 1, player)),
            };

        public BattleHistory BeginCard(Card card)
        {
            if (CurrentCard != null)
                throw new InvalidOperationException("A turn draws exactly one card.");
            return WithCurrentCard(new CardLog(Current.TurnId, card));
        }

        public BattleHistory AddActionOps(ImmutableArray<BoardOp> ops) =>
            WithCurrentCard(CurrentCard with { ActionOps = CurrentCard.ActionOps.AddRange(ops) });

        public BattleHistory RecordRevert()
        {
            var target = FindPreviousCard();
            var targetOps = target?.Ops ?? ImmutableArray<BoardOp>.Empty;
            var builder = ImmutableArray.CreateBuilder<BoardOp>(targetOps.Length);
            for (var i = targetOps.Length - 1; i >= 0; i--)
                builder.Add(BoardOps.Inverse(targetOps[i]));
            var inverse = builder.MoveToImmutable();

            var targetTurnId = target?.TurnId ?? GameStartedEvent.BeforeFirstTurn;
            var isReplay = target != null && !target.IsForward;
            var direction = isReplay ? RevertDirection.Replay : RevertDirection.Rewind;
            return WithCurrentCard(
                CurrentCard with
                {
                    RevertLog = new RevertLog(targetTurnId, direction),
                    RevertOps = inverse,
                }
            );
        }

        public bool Equals(BattleHistory other) =>
            other != null && ImmutableContentEquality.AreEqual(Logs, other.Logs);

        public override int GetHashCode() => Logs.Count;

        private BattleHistory WithCurrentCard(CardLog cardLog) =>
            this with
            {
                Logs = Logs.SetItem(Logs.Count - 1, Current with { CardLog = cardLog }),
            };

        private CardLog FindPreviousCard() => Logs.Count >= 2 ? Logs[Logs.Count - 2].CardLog : null;
    }
}
