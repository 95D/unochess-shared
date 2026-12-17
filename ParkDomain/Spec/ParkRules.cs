using System;
using UnoChessShared.ParkDomain.Model.Space;

namespace UnoChessShared.ParkDomain.Spec
{
    /// <summary>
    /// A set of park rules the server and client share as constants.
    /// </summary>
    public static class ParkRules
    {
        public const int Capacity = 50;

        public const int DirectionCount = 16;

        public const float WalkSpeed = 3f;

        public const float RunSpeed = 6f;

        public const float DashDistance = 4f;

        public const float JumpDistance = 2f;

        /// <summary>
        /// Up to one second's worth of commands may arrive at once.
        /// </summary>
        public const int MaxCommandsPerSecond = 15;

        public static readonly ParkBounds Bounds = new ParkBounds(-25f, 25f, -25f, 25f);

        public static readonly ParkPosition Spawn = new ParkPosition(0f, 0f);

        public static readonly TimeSpan DashDuration = TimeSpan.FromSeconds(0.25);

        public static readonly TimeSpan DashCooldown = TimeSpan.FromSeconds(1.5);

        public static readonly TimeSpan JumpDuration = TimeSpan.FromSeconds(0.5);

        public static readonly TimeSpan JumpCooldown = TimeSpan.FromSeconds(1);

        /// <summary>
        /// How far in the past a command's time is trusted as is.
        /// </summary>
        public static readonly TimeSpan MaxCommandDelay = TimeSpan.FromMilliseconds(200);

        /// <summary>
        /// How long a friendly match invite waits for its answer.
        /// </summary>
        public static readonly TimeSpan InviteLifetime = TimeSpan.FromSeconds(60);

        /// <summary>
        /// How long a departed player's state is kept for its return;
        /// longer than the quota takes to refill, so leaving and returning never refills it early.
        /// </summary>
        public static readonly TimeSpan StayRetention = TimeSpan.FromMinutes(5);
    }
}
