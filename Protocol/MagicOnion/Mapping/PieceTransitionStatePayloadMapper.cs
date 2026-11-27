using System;
using UnoChessShared.BattleDomain.Model;
using UnoChessShared.Protocol.Mapping.IndexTables;
using UnoChessShared.Protocol.Payloads.Battle.Model;

namespace UnoChessShared.Protocol.Mapping
{
    /// <summary>
    /// A pure mapper between <see cref="PieceTransitionState"/> and <see cref="PieceTransitionStatePayload"/>.
    /// </summary>
    public static class PieceTransitionStatePayloadMapper
    {
        public static PieceTransitionStatePayload ToWire(PieceTransitionState state)
        {
            if (state == null)
                throw new ArgumentNullException(nameof(state));
            return new PieceTransitionStatePayload
            {
                Type = PieceTypeIndexTable.ToWire(state.Type),
                Owner = PlayerColorIndexTable.ToWire(state.Owner),
                Square = state.Square,
                HasMoved = state.HasMoved,
                Channel = PieceChannelIndexTable.ToWire(state.Channel),
            };
        }

        public static PieceTransitionState ToDomain(PieceTransitionStatePayload state)
        {
            if (state == null)
                throw new ArgumentNullException(nameof(state));
            return new PieceTransitionState(
                PieceTypeIndexTable.ToDomain(state.Type),
                PlayerColorIndexTable.ToDomain(state.Owner),
                state.Square,
                state.HasMoved,
                PieceChannelIndexTable.ToDomain(state.Channel)
            );
        }
    }
}
