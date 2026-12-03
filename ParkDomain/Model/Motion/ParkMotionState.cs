using System;
using UnoChessShared.ParkDomain.Enums;
using UnoChessShared.ParkDomain.Model.Space;
using UnoChessShared.ParkDomain.Spec;

namespace UnoChessShared.ParkDomain.Model.Motion
{
    /// <summary>
    /// A player's motion from a confirmed start: an optional discrete action, then a move or a stop.
    /// </summary>
    public sealed record ParkMotionState(
        ParkPosition Origin,
        DateTimeOffset StartedAt,
        ParkDirection Heading,
        bool IsMoving,
        bool IsRunning,
        ParkDiscreteActionKind DiscreteAction,
        ParkDirection DiscreteActionDirection,
        DateTimeOffset DashReadyAt,
        DateTimeOffset JumpReadyAt
    )
    {
        private static readonly ParkDirection InitialHeading = new ParkDirection(0);

        public DateTimeOffset DiscreteActionEndsAt =>
            StartedAt + DiscreteActionDuration(DiscreteAction);

        public static ParkMotionState StandingAt(ParkPosition position, DateTimeOffset at) =>
            new ParkMotionState(
                Origin: position,
                StartedAt: at,
                Heading: InitialHeading,
                IsMoving: false,
                IsRunning: false,
                DiscreteAction: ParkDiscreteActionKind.None,
                DiscreteActionDirection: InitialHeading,
                DashReadyAt: at,
                JumpReadyAt: at
            );

        public bool IsActingAt(DateTimeOffset at) =>
            DiscreteAction != ParkDiscreteActionKind.None && at < DiscreteActionEndsAt;

        /// <summary>
        /// Before <see cref="StartedAt"/> the player stands at <see cref="Origin"/>; walls stop only the axis they block.
        /// </summary>
        public ParkPosition PositionAt(DateTimeOffset at)
        {
            var remaining = Math.Max(0.0, (at - StartedAt).TotalSeconds);
            var position = Origin;
            if (DiscreteAction != ParkDiscreteActionKind.None)
            {
                var duration = DiscreteActionDuration(DiscreteAction).TotalSeconds;
                var acting = Math.Min(remaining, duration);
                position = Advance(
                    position,
                    DiscreteActionDirection,
                    DiscreteActionDistance(DiscreteAction) / duration * acting
                );
                remaining -= acting;
            }
            return IsMoving && remaining > 0
                ? Advance(position, Heading, Speed * remaining)
                : position;
        }

        /// <param name="at">The confirmed time of the command, not earlier than <see cref="StartedAt"/>.</param>
        public ParkRejection Check(ParkMotionCommand command, DateTimeOffset at)
        {
            if (command == null)
                throw new ArgumentNullException(nameof(command));
            return command.Kind switch
            {
                ParkMotionCommandKind.Stop or ParkMotionCommandKind.Move => IsActingAt(at)
                    ? ParkRejection.Busy
                    : ParkRejection.None,
                ParkMotionCommandKind.Dash => CheckDiscreteAction(at, DashReadyAt),
                ParkMotionCommandKind.Jump => CheckDiscreteAction(at, JumpReadyAt),
                _ => ParkRejection.InvalidCommand,
            };
        }

        /// <summary>
        /// A command <see cref="Check"/> rejects throws; a discrete action runs to its end, then the move or stop it interrupted resumes.
        /// </summary>
        public ParkMotionState Apply(ParkMotionCommand command, DateTimeOffset at)
        {
            var rejection = Check(command, at);
            if (rejection != ParkRejection.None)
                throw new InvalidOperationException($"The command is rejected: {rejection}.");
            var origin = PositionAt(at);
            return command.Kind switch
            {
                ParkMotionCommandKind.Stop => StoppedAt(at),
                ParkMotionCommandKind.Move => this with
                {
                    Origin = origin,
                    StartedAt = at,
                    Heading = command.Direction,
                    IsMoving = true,
                    IsRunning = command.IsRunning,
                    DiscreteAction = ParkDiscreteActionKind.None,
                    DiscreteActionDirection = command.Direction,
                },
                ParkMotionCommandKind.Dash => this with
                {
                    Origin = origin,
                    StartedAt = at,
                    DiscreteAction = ParkDiscreteActionKind.Dash,
                    DiscreteActionDirection = command.Direction,
                    DashReadyAt = at + ParkRules.DashCooldown,
                },
                ParkMotionCommandKind.Jump => this with
                {
                    Origin = origin,
                    StartedAt = at,
                    DiscreteAction = ParkDiscreteActionKind.Jump,
                    DiscreteActionDirection = command.Direction,
                    JumpReadyAt = at + ParkRules.JumpCooldown,
                },
                _ => throw new ArgumentOutOfRangeException(
                    nameof(command),
                    command.Kind,
                    "A command kind is unknown."
                ),
            };
        }

        /// <summary>
        /// Stands the player still where it is at that time; everything but its motion carries over.
        /// </summary>
        public ParkMotionState StoppedAt(DateTimeOffset at) =>
            this with
            {
                Origin = PositionAt(at),
                StartedAt = at,
                IsMoving = false,
                IsRunning = false,
                DiscreteAction = ParkDiscreteActionKind.None,
                DiscreteActionDirection = Heading,
            };

        public override string ToString() =>
            $"{Origin} @{StartedAt.UtcTicks} {Heading} moving={IsMoving} running={IsRunning}"
            + (
                DiscreteAction == ParkDiscreteActionKind.None
                    ? ""
                    : $" {DiscreteAction} {DiscreteActionDirection}"
            );

        private float Speed => IsRunning ? ParkRules.RunSpeed : ParkRules.WalkSpeed;

        private ParkRejection CheckDiscreteAction(DateTimeOffset at, DateTimeOffset readyAt)
        {
            if (IsActingAt(at))
                return ParkRejection.Busy;
            return at < readyAt ? ParkRejection.CoolingDown : ParkRejection.None;
        }

        private static ParkPosition Advance(
            ParkPosition from,
            ParkDirection direction,
            double distance
        ) =>
            ParkRules.Bounds.Clamp(
                new ParkPosition(
                    (float)(from.X + direction.X * distance),
                    (float)(from.Z + direction.Z * distance)
                )
            );

        private static TimeSpan DiscreteActionDuration(ParkDiscreteActionKind action) =>
            action switch
            {
                ParkDiscreteActionKind.Dash => ParkRules.DashDuration,
                ParkDiscreteActionKind.Jump => ParkRules.JumpDuration,
                _ => TimeSpan.Zero,
            };

        private static double DiscreteActionDistance(ParkDiscreteActionKind action) =>
            action switch
            {
                ParkDiscreteActionKind.Dash => ParkRules.DashDistance,
                ParkDiscreteActionKind.Jump => ParkRules.JumpDistance,
                _ => 0.0,
            };
    }
}
