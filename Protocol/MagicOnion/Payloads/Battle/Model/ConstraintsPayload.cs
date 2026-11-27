using System.Collections.Generic;
using MessagePack;

namespace UnoChessShared.Protocol.Payloads.Battle.Model
{
    /// <summary>
    /// A match's confirmed board constraints, which the client turns into a ConstraintSpec for ChessRules and ActionRules highlights.
    /// </summary>
    [MessagePackObject]
    public sealed class ConstraintsPayload
    {
        [Key(0)]
        public bool IsCastlingEnabled { get; set; }

        [Key(1)]
        public bool IsEnPassantEnabled { get; set; }

        [Key(2)]
        public int HomeRanks { get; set; }

        /// <summary>
        /// Piece type wire id (PieceTypeIndexTable) → maximum owned count; -1 (ConstraintSpec.Unlimited) means no limit.
        /// </summary>
        [Key(3)]
        public Dictionary<byte, int> OwnershipLimits { get; set; }
    }
}
