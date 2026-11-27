using System;
using System.Collections.Immutable;
using System.IO;
using System.Linq;
using UnoChessShared.BattleDomain.Spec;
using UnoChessShared.Protocol.Mapping.IndexTables;
using UnoChessShared.Protocol.Payloads.Battle.Model;

namespace UnoChessShared.Protocol.Mapping
{
    /// <summary>
    /// A pure mapper between <see cref="ConstraintSpec"/> and <see cref="ConstraintsPayload"/>.
    /// </summary>
    public static class ConstraintsPayloadMapper
    {
        public static ConstraintsPayload ToWire(ConstraintSpec spec)
        {
            if (spec == null)
                throw new ArgumentNullException(nameof(spec));
            return new ConstraintsPayload
            {
                IsCastlingEnabled = spec.IsCastlingEnabled,
                IsEnPassantEnabled = spec.IsEnPassantEnabled,
                HomeRanks = spec.HomeRanks,
                OwnershipLimits = spec.OwnershipLimits.ToDictionary(
                    kv => PieceTypeIndexTable.ToWire(kv.Key),
                    kv => kv.Value
                ),
            };
        }

        public static ConstraintSpec ToDomain(ConstraintsPayload payload)
        {
            if (payload == null)
                throw new ArgumentNullException(nameof(payload));
            if (payload.OwnershipLimits == null)
                throw new InvalidDataException("The constraints have no ownership limits.");
            if (!ConstraintSpec.IsValidHomeRanks(payload.HomeRanks))
                throw new InvalidDataException(
                    $"HomeRanks {payload.HomeRanks} is outside {ConstraintSpec.MinHomeRanks}-{ConstraintSpec.MaxHomeRanks}."
                );
            return new ConstraintSpec
            {
                IsCastlingEnabled = payload.IsCastlingEnabled,
                IsEnPassantEnabled = payload.IsEnPassantEnabled,
                HomeRanks = payload.HomeRanks,
                OwnershipLimits = payload.OwnershipLimits.ToImmutableDictionary(
                    kv => PieceTypeIndexTable.ToDomain(kv.Key),
                    kv => kv.Value
                ),
            };
        }
    }
}
