using MessagePack;

namespace UnoChessShared.Protocol.Payloads.Battle.Model
{
    /// <summary>
    /// A battle payload carrying a snapshot of a single piece.
    /// </summary>
    [MessagePackObject]
    public sealed class PieceSnapshotPayload
    {
        [Key(0)]
        public int Id { get; set; }

        [Key(1)]
        public byte Type { get; set; }

        [Key(2)]
        public byte Owner { get; set; }

        /// <inheritdoc cref="BattleDomain.Model.PieceSnapshot.Square"/>
        [Key(3)]
        public int Square { get; set; }

        [Key(4)]
        public bool HasMoved { get; set; }
    }
}
