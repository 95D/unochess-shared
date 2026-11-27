using MessagePack;
using UnoChessShared.BattleDomain.BoardSquare;

namespace UnoChessShared.Protocol.Payloads.Battle.Model
{
    /// <inheritdoc cref="BattleDomain.Model.PieceTransitionState"/>
    [MessagePackObject]
    public sealed class PieceTransitionStatePayload
    {
        [Key(0)]
        public byte Type { get; set; }

        [Key(1)]
        public byte Owner { get; set; }

        [Key(2)]
        public int Square { get; set; } = SquareIndex.None;

        [Key(3)]
        public bool HasMoved { get; set; }

        [Key(4)]
        public byte Channel { get; set; }
    }
}
