using System;
using UnoChessShared.BattleDomain.Model;
using UnoChessShared.Protocol.Mapping.IndexTables;
using UnoChessShared.Protocol.Payloads.Battle.Model;

namespace UnoChessShared.Protocol.Mapping
{
    /// <summary>
    /// A pure mapper between <see cref="BoardOp"/> and <see cref="BoardOpPayload"/>.
    /// </summary>
    public static class BoardOpPayloadMapper
    {
        public static BoardOpPayload ToWire(BoardOp op)
        {
            if (op == null)
                throw new ArgumentNullException(nameof(op));
            return new BoardOpPayload
            {
                Type = BoardOpTypeIndexTable.ToWire(op.Type),
                PieceId = op.PieceId,
                Before = PieceTransitionStatePayloadMapper.ToWire(op.Before),
                After = PieceTransitionStatePayloadMapper.ToWire(op.After),
                OtherPieceId = op.OtherPieceId,
            };
        }

        public static BoardOp ToDomain(BoardOpPayload op)
        {
            if (op == null)
                throw new ArgumentNullException(nameof(op));
            return new BoardOp(
                BoardOpTypeIndexTable.ToDomain(op.Type),
                op.PieceId,
                PieceTransitionStatePayloadMapper.ToDomain(op.Before),
                PieceTransitionStatePayloadMapper.ToDomain(op.After),
                op.OtherPieceId
            );
        }
    }
}
