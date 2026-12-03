using System;
using UnoChessShared.ParkDomain.Spec;

namespace UnoChessShared.ParkDomain.Model.Player
{
    /// <summary>
    /// A quota of motion commands that refills with time, up to one second of <see cref="ParkRules.MaxCommandsPerSecond"/>.
    /// </summary>
    internal readonly struct MemberCommandQuota
    {
        private MemberCommandQuota(float commands, DateTimeOffset updatedAt)
        {
            Commands = commands;
            UpdatedAt = updatedAt;
        }

        public float Commands { get; }
        public DateTimeOffset UpdatedAt { get; }

        public static MemberCommandQuota Full(DateTimeOffset now) =>
            new MemberCommandQuota(ParkRules.MaxCommandsPerSecond, now);

        /// <summary>
        /// Time running backwards refills nothing.
        /// </summary>
        public MemberCommandQuota RefilledAt(DateTimeOffset now)
        {
            if (now <= UpdatedAt)
                return this;
            var seconds = (float)(now - UpdatedAt).TotalSeconds;
            return new MemberCommandQuota(
                Math.Min(
                    ParkRules.MaxCommandsPerSecond,
                    Commands + ParkRules.MaxCommandsPerSecond * seconds
                ),
                now
            );
        }

        public bool TryTake(out MemberCommandQuota rest)
        {
            var hasCommand = Commands >= 1f;
            rest = hasCommand ? new MemberCommandQuota(Commands - 1f, UpdatedAt) : this;
            return hasCommand;
        }
    }
}
