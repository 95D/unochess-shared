using MessagePack;
using UnoChessShared.BattleDomain.Model;

namespace UnoChessShared.Protocol.Payloads.Battle.Model
{
    /// <summary>
    /// A battle payload carrying the smallest unit of board-state change.
    /// </summary>
    [MessagePackObject]
    public sealed class BoardOpPayload
    {
        [Key(0)]
        public byte Type { get; set; }

        [Key(1)]
        public int PieceId { get; set; }

        [Key(2)]
        public PieceTransitionStatePayload Before { get; set; }

        [Key(3)]
        public PieceTransitionStatePayload After { get; set; }

        /// <inheritdoc cref="BattleDomain.Model.BoardOp.OtherPieceId"/>
        [Key(4)]
        public int OtherPieceId { get; set; } = PieceIds.None;
    }
}
