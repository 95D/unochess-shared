using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using UnoChessShared.BattleDomain.Enums;
using UnoChessShared.BattleDomain.Model;
using UnoChessShared.BattleDomain.Spec;

namespace UnoChessShared.BattleDomain.Rule
{
    /// <summary>
    /// A bundle of the facts move judgement needs besides the move itself.
    /// </summary>
    public sealed class MoveContext
    {
        public MoveContext(
            BoardState board,
            ConstraintSpec constraints,
            EnPassantInfo enPassant,
            IReadOnlyCollection<int> lockedPieceIds,
            PlayerColor player
        )
        {
            Board = board ?? throw new ArgumentNullException(nameof(board));
            Constraints = constraints ?? throw new ArgumentNullException(nameof(constraints));
            EnPassant = enPassant ?? throw new ArgumentNullException(nameof(enPassant));
            LockedPieceIds = (
                lockedPieceIds ?? throw new ArgumentNullException(nameof(lockedPieceIds))
            ).ToImmutableHashSet();
            Player = player;
        }

        public BoardState Board { get; }
        public ConstraintSpec Constraints { get; }
        public EnPassantInfo EnPassant { get; }

        public IReadOnlyCollection<int> LockedPieceIds { get; }

        public PlayerColor Player { get; }
    }
}
