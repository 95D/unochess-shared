using System;
using UnoChessShared.ParkDomain.Spec;

namespace UnoChessShared.ParkDomain.Model.Space
{
    /// <summary>
    /// A heading quantized to one of <see cref="ParkRules.DirectionCount"/> directions, counted counterclockwise from +X.
    /// </summary>
    public readonly struct ParkDirection : IEquatable<ParkDirection>
    {
        private static readonly ParkPosition[] UnitVectors = BuildUnitVectors();

        public ParkDirection(int index)
        {
            if (index < 0 || index >= ParkRules.DirectionCount)
                throw new ArgumentOutOfRangeException(
                    nameof(index),
                    index,
                    "A direction index is out of range."
                );
            Index = index;
        }

        public int Index { get; }

        public float X => UnitVectors[Index].X;
        public float Z => UnitVectors[Index].Z;

        /// <summary>
        /// Quantizes a stick or move vector to the nearest direction; a zero or non-finite vector throws.
        /// </summary>
        public static ParkDirection FromVector(float x, float z)
        {
            var hasHeading = float.IsFinite(x) && float.IsFinite(z) && (x != 0f || z != 0f);
            if (!hasHeading)
                throw new ArgumentException("A heading needs a non-zero finite vector.", nameof(x));
            var turns = Math.Atan2(z, x) / (2 * Math.PI);
            var index = (int)Math.Round(turns * ParkRules.DirectionCount);
            return new ParkDirection(
                (index % ParkRules.DirectionCount + ParkRules.DirectionCount)
                    % ParkRules.DirectionCount
            );
        }

        public bool Equals(ParkDirection other) => Index == other.Index;

        public override bool Equals(object obj) => obj is ParkDirection other && Equals(other);

        public override int GetHashCode() => Index;

        public static bool operator ==(ParkDirection left, ParkDirection right) =>
            left.Equals(right);

        public static bool operator !=(ParkDirection left, ParkDirection right) =>
            !left.Equals(right);

        public override string ToString() => $"dir{Index}";

        private static ParkPosition[] BuildUnitVectors()
        {
            var vectors = new ParkPosition[ParkRules.DirectionCount];
            for (var i = 0; i < vectors.Length; i++)
            {
                var angle = 2 * Math.PI * i / ParkRules.DirectionCount;
                vectors[i] = new ParkPosition(OnAxis(Math.Cos(angle)), OnAxis(Math.Sin(angle)));
            }
            return vectors;
        }

        /// <summary>
        /// Snaps the cosine and sine of the axis directions to exact 0 and ±1, so axis motion stays on its axis.
        /// </summary>
        private static float OnAxis(double component)
        {
            var rounded = Math.Round(component);
            return Math.Abs(component - rounded) < 1e-9 ? (float)rounded : (float)component;
        }
    }
}
