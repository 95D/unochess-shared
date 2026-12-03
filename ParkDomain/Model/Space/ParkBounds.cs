using System;

namespace UnoChessShared.ParkDomain.Model.Space
{
    /// <summary>
    /// An axis-aligned walkable area of the park, edges included.
    /// </summary>
    public sealed record ParkBounds(float MinX, float MaxX, float MinZ, float MaxZ)
    {
        public ParkPosition Clamp(ParkPosition position) =>
            new ParkPosition(
                Math.Clamp(position.X, MinX, MaxX),
                Math.Clamp(position.Z, MinZ, MaxZ)
            );

        public override string ToString() => $"X {MinX} ~ {MaxX}, Z {MinZ} ~ {MaxZ}";
    }
}
