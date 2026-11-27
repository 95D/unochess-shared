using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using UnoChessShared.BattleDomain.Event;

namespace UnoChessShared.BattleDomain.Engine
{
    /// <summary>
    /// A per-call buffer of game events that issues their Seq and commits or discards them as one batch without Seq gaps.
    /// </summary>
    internal sealed class GameEventBuffer
    {
        private readonly List<GameEvent> _events = new List<GameEvent>();
        private long _committedSeq;
        private long _seq;

        /// <summary>
        /// Seq of the last committed event, or 0 before any commit.
        /// </summary>
        public long LastSeq => _committedSeq;

        public long Emit(Func<long, GameEvent> create)
        {
            _events.Add(create(++_seq));
            return _seq;
        }

        public ImmutableArray<GameEvent> Flush()
        {
            var events = _events.ToImmutableArray();
            _events.Clear();
            _committedSeq = _seq;
            return events;
        }

        public void Discard()
        {
            _events.Clear();
            _seq = _committedSeq;
        }

        public void RequireEmpty()
        {
            if (_seq != _committedSeq)
                throw new InvalidOperationException(
                    $"The buffer holds events {_committedSeq + 1} to {_seq} that no call committed."
                );
        }
    }
}
