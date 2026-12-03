using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using UnoChessShared.ParkDomain.Enums;
using UnoChessShared.ParkDomain.Event;
using UnoChessShared.ParkDomain.Model.Motion;
using UnoChessShared.ParkDomain.Model.Player;
using UnoChessShared.ParkDomain.Model.Result;
using UnoChessShared.ParkDomain.Spec;

namespace UnoChessShared.ParkDomain.Engine
{
    /// <summary>
    /// A server-authoritative park engine and the Aggregate Root of one park zone.
    /// It has no clock and is not thread-safe: callers pass the time and serialize calls.
    /// </summary>
    public sealed class ParkEngine
    {
        private ImmutableDictionary<string, MemberState> _members = ImmutableDictionary<
            string,
            MemberState
        >.Empty;
        private ImmutableDictionary<string, RetainedMemberState> _retained = ImmutableDictionary<
            string,
            RetainedMemberState
        >.Empty;
        private long _nextEntryId = 1;

        public IReadOnlyList<ParkMember> Members =>
            _members.Values.Select(s => s.ToMember()).ToList();

        public ParkMember FindMember(string playerId) =>
            _members.TryGetValue(playerId, out var state) ? state.ToMember() : null;

        /// <summary>
        /// Stands the player still where it is if it is already in, where it left if it returns within
        /// <see cref="ParkRules.StayRetention"/>, or at the spawn; the rest of its state carries over.
        /// A new player is rejected once the park holds <see cref="ParkRules.Capacity"/> players.
        /// </summary>
        public ParkEntryResult Enter(ParkProfile profile, DateTimeOffset now)
        {
            if (profile == null)
                throw new ArgumentNullException(nameof(profile));
            if (string.IsNullOrEmpty(profile.PlayerId))
                throw new ArgumentException("A player id is required.", nameof(profile));
            if (string.IsNullOrEmpty(profile.CharacterId))
                throw new ArgumentException("A character id is required.", nameof(profile));
            var isFullForNewcomer =
                !_members.ContainsKey(profile.PlayerId) && _members.Count >= ParkRules.Capacity;
            if (isFullForNewcomer)
                return ParkEntryResult.Fail(ParkRejection.ParkFull);

            ForgetExpiredRetainedStates(now);
            var entry = new ParkEntry(profile.PlayerId, _nextEntryId++);
            var state = CreateMemberState(entry, profile, now);
            _retained = _retained.Remove(profile.PlayerId);
            _members = _members.SetItem(profile.PlayerId, state);

            var others = _members
                .Values.Where(s => s.Entry != entry)
                .Select(s => s.ToMember())
                .ToImmutableArray();
            return ParkEntryResult.Success(entry, state.ToMember(), others);
        }

        /// <summary>
        /// Applies a motion command at its confirmed time: the command's own time moved into
        /// <see cref="ParkRules.MaxCommandDelay"/> before now, and never before the current motion started.
        /// Every command within the rate limit spends one from the player's command quota, rejected or not.
        /// </summary>
        public ParkResult Command(ParkEntry entry, ParkMotionCommand command, DateTimeOffset now)
        {
            if (command == null)
                throw new ArgumentNullException(nameof(command));
            if (!TryFindState(entry, out var state))
                return ParkResult.Fail(ParkRejection.NotInPark);
            if (!state.Quota.RefilledAt(now).TryTake(out var quota))
                return ParkResult.Fail(ParkRejection.RateLimited);

            var at = ConfirmedTime(command.IssuedAt, state.Motion, now);
            var rejection = state.Motion.Check(command, at);
            if (rejection != ParkRejection.None)
            {
                _members = _members.SetItem(entry.PlayerId, state with { Quota = quota });
                return ParkResult.Fail(rejection);
            }

            var motion = state.Motion.Apply(command, at);
            _members = _members.SetItem(
                entry.PlayerId,
                state with
                {
                    Motion = motion,
                    Quota = quota,
                }
            );
            return ParkResult.Success(
                new PlayerMotionChangedEvent(entry.PlayerId, motion, at != command.IssuedAt)
            );
        }

        public ParkResult ChangeCharacter(ParkEntry entry, string characterId)
        {
            if (string.IsNullOrEmpty(characterId))
                throw new ArgumentException("A character id is required.", nameof(characterId));
            if (!TryFindState(entry, out var state))
                return ParkResult.Fail(ParkRejection.NotInPark);
            if (state.CharacterId == characterId)
                return ParkResult.Unchanged;

            _members = _members.SetItem(entry.PlayerId, state with { CharacterId = characterId });
            return ParkResult.Success(new PlayerCharacterChangedEvent(entry.PlayerId, characterId));
        }

        /// <summary>
        /// Removes the player and keeps its state, stopped where it is, for <see cref="ParkRules.StayRetention"/>.
        /// </summary>
        public ParkResult Leave(ParkEntry entry, DateTimeOffset now)
        {
            if (!TryFindState(entry, out var state))
                return ParkResult.Fail(ParkRejection.NotInPark);

            _members = _members.Remove(entry.PlayerId);
            ForgetExpiredRetainedStates(now);
            var leftAt = DepartureTime(state, now);
            _retained = _retained.SetItem(
                entry.PlayerId,
                new RetainedMemberState(state.Motion.StoppedAt(leftAt), state.Quota, leftAt)
            );
            return ParkResult.Success(new PlayerLeftEvent(entry.PlayerId));
        }

        private bool TryFindState(ParkEntry entry, out MemberState state)
        {
            if (entry == null)
                throw new ArgumentNullException(nameof(entry));
            return _members.TryGetValue(entry.PlayerId, out state) && state.Entry == entry;
        }

        private MemberState CreateMemberState(
            ParkEntry entry,
            ParkProfile profile,
            DateTimeOffset now
        )
        {
            ParkMotionState motion;
            MemberCommandQuota quota;
            if (_members.TryGetValue(profile.PlayerId, out var current))
            {
                motion = current.Motion.StoppedAt(Latest(now, current.Motion.StartedAt));
                quota = current.Quota;
            }
            else if (_retained.TryGetValue(profile.PlayerId, out var retained))
            {
                motion = retained.Motion.StoppedAt(Latest(now, retained.Motion.StartedAt));
                quota = retained.Quota;
            }
            else
            {
                motion = ParkMotionState.StandingAt(ParkRules.Spawn, now);
                quota = MemberCommandQuota.Full(now);
            }
            return new MemberState(entry, profile.Nickname, profile.CharacterId, motion, quota);
        }

        private static DateTimeOffset ConfirmedTime(
            DateTimeOffset issuedAt,
            ParkMotionState current,
            DateTimeOffset now
        )
        {
            var earliest = Latest(now - ParkRules.MaxCommandDelay, current.StartedAt);
            var notInFuture = issuedAt > now ? now : issuedAt;
            return Latest(notInFuture, earliest);
        }

        /// <summary>
        /// A clock running backwards must not start the retention before the player last acted.
        /// </summary>
        private static DateTimeOffset DepartureTime(MemberState state, DateTimeOffset now) =>
            Latest(Latest(now, state.Quota.UpdatedAt), state.Motion.StartedAt);

        private static DateTimeOffset Latest(DateTimeOffset a, DateTimeOffset b) => a > b ? a : b;

        private void ForgetExpiredRetainedStates(DateTimeOffset now)
        {
            var expired = _retained
                .Where(pair => now - pair.Value.LeftAt > ParkRules.StayRetention)
                .Select(pair => pair.Key);
            _retained = _retained.RemoveRange(expired);
        }
    }
}
