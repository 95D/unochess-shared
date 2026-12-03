using System.Collections.Immutable;
using UnoChessShared.ParkDomain.Enums;
using UnoChessShared.ParkDomain.Event;
using UnoChessShared.ParkDomain.Model.Player;

namespace UnoChessShared.ParkDomain.Model.Result
{
    /// <summary>
    /// An entry outcome; on success <see cref="Others"/> excludes the entering player, on failure only the rejection is set.
    /// </summary>
    public sealed class ParkEntryResult
    {
        private ParkEntryResult(
            ParkRejection rejection,
            ParkEntry entry,
            ParkMember me,
            ImmutableArray<ParkMember> others,
            ImmutableArray<ParkEvent> events
        )
        {
            Rejection = rejection;
            Entry = entry;
            Me = me;
            Others = others;
            Events = events;
        }

        public bool IsSuccess => Rejection == ParkRejection.None;
        public ParkRejection Rejection { get; }
        public ParkEntry Entry { get; }
        public ParkMember Me { get; }
        public ImmutableArray<ParkMember> Others { get; }
        public ImmutableArray<ParkEvent> Events { get; }

        internal static ParkEntryResult Success(
            ParkEntry entry,
            ParkMember me,
            ImmutableArray<ParkMember> others
        ) =>
            new ParkEntryResult(
                ParkRejection.None,
                entry,
                me,
                others,
                ImmutableArray.Create<ParkEvent>(new PlayerEnteredEvent(me))
            );

        internal static ParkEntryResult Fail(ParkRejection rejection) =>
            new ParkEntryResult(
                rejection,
                null,
                null,
                ImmutableArray<ParkMember>.Empty,
                ImmutableArray<ParkEvent>.Empty
            );
    }
}
