using System;
using UnoChessShared.BattleDomain.Model;
using UnoChessShared.Protocol.Mapping.IndexTables;
using UnoChessShared.Protocol.Payloads.Battle.Model;

namespace UnoChessShared.Protocol.Mapping
{
    /// <summary>
    /// A pure mapper between <see cref="PieceSnapshot"/> and <see cref="PieceSnapshotPayload"/>.
    /// </summary>
    public static class PieceSnapshotPayloadMapper
    {
        public static PieceSnapshotPayload ToWire(PieceSnapshot piece)
        {
            if (piece == null)
                throw new ArgumentNullException(nameof(piece));
            return new PieceSnapshotPayload
            {
                Id = piece.Id,
                Type = PieceTypeIndexTable.ToWire(piece.Type),
                Owner = PlayerColorIndexTable.ToWire(piece.Owner),
                Square = piece.Square,
                HasMoved = piece.HasMoved,
            };
        }

        public static PieceSnapshot ToDomain(PieceSnapshotPayload piece)
        {
            if (piece == null)
                throw new ArgumentNullException(nameof(piece));
            return new PieceSnapshot(
                piece.Id,
                PieceTypeIndexTable.ToDomain(piece.Type),
                PlayerColorIndexTable.ToDomain(piece.Owner),
                piece.Square,
                piece.HasMoved
            );
        }
    }
}
