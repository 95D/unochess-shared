using System;
using System.Collections.Immutable;
using UnoChessShared.BattleDomain.Enums;
using UnoChessShared.BattleDomain.Event;
using UnoChessShared.Utility.Equality;

namespace UnoChessShared.BattleDomain.Engine
{
    /// <summary>
    /// An engine call outcome carrying the emitted events on success or the rejection reason on failure.
    /// </summary>
    public sealed record EngineResult
    {
        private EngineResult() { }

        public bool IsSuccess => Rejection == CommandRejection.None;
        public CommandRejection Rejection { get; private init; }
        public ImmutableArray<GameEvent> Events { get; private init; } =
            ImmutableArray<GameEvent>.Empty;

        internal static EngineResult Success(ImmutableArray<GameEvent> events) =>
            new EngineResult { Events = events };

        internal static EngineResult Fail(CommandRejection rejection)
        {
            if (rejection == CommandRejection.None)
                throw new ArgumentException(
                    "A failed result needs a rejection reason.",
                    nameof(rejection)
                );
            return new EngineResult { Rejection = rejection };
        }

        public bool Equals(EngineResult other) =>
            other != null
            && Rejection == other.Rejection
            && ImmutableContentEquality.AreEqual(Events, other.Events);

        public override int GetHashCode() => HashCode.Combine(Rejection, Events.Length);
    }
}
