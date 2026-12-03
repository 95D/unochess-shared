using System;
using UnoChessShared.ParkDomain.Model.Motion;
using UnoChessShared.ParkDomain.Spec;

namespace UnoChessShared.ParkDomain.Model.Player
{
    /// <summary>
    /// A departed player's motion, stopped where it left with its cooldowns, and its command quota,
    /// kept for <see cref="ParkRules.StayRetention"/>.
    /// </summary>
    internal sealed record RetainedMemberState(
        ParkMotionState Motion,
        MemberCommandQuota Quota,
        DateTimeOffset LeftAt
    );
}
