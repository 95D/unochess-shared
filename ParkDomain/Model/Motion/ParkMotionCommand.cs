using System;
using UnoChessShared.ParkDomain.Enums;
using UnoChessShared.ParkDomain.Model.Space;

namespace UnoChessShared.ParkDomain.Model.Motion
{
    /// <summary>
    /// A motion command a player sends, stamped with the client's estimate of server time.
    /// A kind ignores the fields it does not use.
    /// </summary>
    public sealed record ParkMotionCommand(
        ParkMotionCommandKind Kind,
        ParkDirection Direction,
        bool IsRunning,
        DateTimeOffset IssuedAt
    )
    {
        public static ParkMotionCommand Stop(DateTimeOffset issuedAt) =>
            new ParkMotionCommand(ParkMotionCommandKind.Stop, default, false, issuedAt);

        public static ParkMotionCommand Move(
            ParkDirection direction,
            bool isRunning,
            DateTimeOffset issuedAt
        ) => new ParkMotionCommand(ParkMotionCommandKind.Move, direction, isRunning, issuedAt);

        public static ParkMotionCommand Dash(ParkDirection direction, DateTimeOffset issuedAt) =>
            new ParkMotionCommand(ParkMotionCommandKind.Dash, direction, false, issuedAt);

        public static ParkMotionCommand Jump(ParkDirection direction, DateTimeOffset issuedAt) =>
            new ParkMotionCommand(ParkMotionCommandKind.Jump, direction, false, issuedAt);

        public override string ToString() =>
            Kind switch
            {
                ParkMotionCommandKind.Stop => $"Stop @{IssuedAt.UtcTicks}",
                ParkMotionCommandKind.Move =>
                    $"Move {Direction} running={IsRunning} @{IssuedAt.UtcTicks}",
                _ => $"{Kind} {Direction} @{IssuedAt.UtcTicks}",
            };
    }
}
