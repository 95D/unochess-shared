using MessagePack;
using UnoChessShared.BattleDomain.BoardSquare;
using UnoChessShared.BattleDomain.Model;

namespace UnoChessShared.Protocol.Payloads.Battle.Event
{
    /// <summary>
    /// A game event granting a player an action budget of a given kind.
    /// </summary>
    [MessagePackObject]
    public sealed class BudgetGrantedEventPayload : GameEventPayload
    {
        [Key(2)]
        public byte Player { get; set; }

        [Key(3)]
        public byte Kind { get; set; }

        [Key(4)]
        public int Count { get; set; }

        [Key(5)]
        public bool IsUniquePerPiece { get; set; }

        [Key(6)]
        public bool IsBudgetOptional { get; set; }

        /// <summary>
        /// En passant target square, meaningful only when <see cref="EnPassantPawnId"/> is not <see cref="PieceIds.None"/>.
        /// </summary>
        [Key(7)]
        public int EnPassantSquare { get; set; } = SquareIndex.None;

        /// <summary>
        /// The pawn en passant would capture (<see cref="PieceIds.None"/> = no en passant this turn).
        /// </summary>
        [Key(8)]
        public int EnPassantPawnId { get; set; } = PieceIds.None;
    }
}
