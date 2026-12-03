using System;
using UnoChessShared.ParkDomain.Model.Player;
using UnoChessShared.Protocol.Payloads.Park;

namespace UnoChessShared.Protocol.Mapping
{
    /// <summary>
    /// A pure mapper between <see cref="ParkMember"/> and <see cref="ParkPlayerPayload"/>.
    /// </summary>
    public static class ParkPlayerPayloadMapper
    {
        public static ParkPlayerPayload ToWire(ParkMember member)
        {
            if (member == null)
                throw new ArgumentNullException(nameof(member));
            return new ParkPlayerPayload
            {
                PlayerId = member.PlayerId,
                Nickname = member.Nickname,
                CharacterId = member.CharacterId,
                Motion = ParkMotionStatePayloadMapper.ToWire(member.Motion),
            };
        }

        public static ParkMember ToDomain(ParkPlayerPayload player)
        {
            if (player == null)
                throw new ArgumentNullException(nameof(player));
            return new ParkMember(
                player.PlayerId,
                player.Nickname,
                player.CharacterId,
                ParkMotionStatePayloadMapper.ToDomain(player.Motion)
            );
        }
    }
}
