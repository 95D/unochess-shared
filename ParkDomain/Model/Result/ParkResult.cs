using System;
using System.Collections.Immutable;
using UnoChessShared.ParkDomain.Enums;
using UnoChessShared.ParkDomain.Event;
using UnoChessShared.Utility.Equality;

namespace UnoChessShared.ParkDomain.Model.Result
{
    /// <summary>
    /// A park engine call outcome carrying the emitted events on success or the rejection reason on failure.
    /// </summary>
    public sealed record ParkResult
    {
        private ParkResult() { }

        public bool IsSuccess => Rejection == ParkRejection.None;
        public ParkRejection Rejection { get; private init; }
        public ImmutableArray<ParkEvent> Events { get; private init; } =
            ImmutableArray<ParkEvent>.Empty;

        internal static ParkResult Unchanged { get; } = new ParkResult();

        internal static ParkResult Success(ParkEvent parkEvent) =>
            new ParkResult { Events = ImmutableArray.Create(parkEvent) };

        internal static ParkResult Fail(ParkRejection rejection) =>
            new ParkResult { Rejection = rejection };

        public bool Equals(ParkResult other) =>
            other != null
            && Rejection == other.Rejection
            && ImmutableContentEquality.AreEqual(Events, other.Events);

        public override int GetHashCode() => HashCode.Combine(Rejection, Events.Length);
    }
}
