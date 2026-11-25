using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using UnoChessShared.BattleDomain.Enums;
using UnoChessShared.Utility.Equality;

namespace UnoChessShared.BattleDomain.Spec
{
    /// <summary>
    /// A rule data block of board constraints.
    /// </summary>
    public sealed record ConstraintSpec
    {
        public const int MinHomeRanks = 1;
        public const int MaxHomeRanks = 4;
        public const int Unlimited = -1;

        /// <summary>
        /// Whether the home ranks are within <see cref="MinHomeRanks"/>..<see cref="MaxHomeRanks"/>.
        /// </summary>
        public static bool IsValidHomeRanks(int ranks) =>
            ranks >= MinHomeRanks && ranks <= MaxHomeRanks;

        /// <summary>
        /// Maximum number owned per piece type; <see cref="Unlimited"/> (any negative value) means no limit.
        /// </summary>
        public ImmutableDictionary<PieceType, int> OwnershipLimits { get; init; } =
            new Dictionary<PieceType, int>
            {
                [PieceType.King] = 1,
                [PieceType.Queen] = 1,
                [PieceType.Rook] = 4,
                [PieceType.Bishop] = 4,
                [PieceType.Knight] = 4,
                [PieceType.Pawn] = Unlimited,
            }.ToImmutableDictionary();

        /// <summary>
        /// Home ranks: the number of ranks counted from each side's own back rank that form its home zone, where summons are allowed.
        /// </summary>
        public int HomeRanks { get; init; } = 2;

        public bool IsCastlingEnabled { get; init; } = true;
        public bool IsEnPassantEnabled { get; init; } = true;

        public bool Equals(ConstraintSpec other) =>
            other != null
            && HomeRanks == other.HomeRanks
            && IsCastlingEnabled == other.IsCastlingEnabled
            && IsEnPassantEnabled == other.IsEnPassantEnabled
            && ImmutableContentEquality.AreEqual(OwnershipLimits, other.OwnershipLimits, (a, b) =>
                a == b
            );

        public override int GetHashCode() =>
            HashCode.Combine(
                HomeRanks,
                IsCastlingEnabled,
                IsEnPassantEnabled,
                OwnershipLimits.Count
            );

        /// <summary>
        /// Whether owning count pieces of this type stays within its ownership limit (a missing or negative limit means unlimited).
        /// </summary>
        public bool IsWithinLimit(PieceType type, int count) =>
            !OwnershipLimits.TryGetValue(type, out var limit) || limit < 0 || count <= limit;
    }
}
