using System;

namespace UnoChessShared.ParkDomain.Model.Space
{
    /// <summary>
    /// A point on the park ground, in world units on the X and Z axes.
    /// </summary>
    public readonly struct ParkPosition : IEquatable<ParkPosition>
    {
        public ParkPosition(float x, float z)
        {
            X = x;
            Z = z;
        }

        public float X { get; }
        public float Z { get; }

        public bool Equals(ParkPosition other) => X.Equals(other.X) && Z.Equals(other.Z);

        public override bool Equals(object obj) => obj is ParkPosition other && Equals(other);

        public override int GetHashCode() => HashCode.Combine(X, Z);

        public static bool operator ==(ParkPosition left, ParkPosition right) => left.Equals(right);

        public static bool operator !=(ParkPosition left, ParkPosition right) =>
            !left.Equals(right);

        public override string ToString() => $"({X:0.###}, {Z:0.###})";
    }
}
