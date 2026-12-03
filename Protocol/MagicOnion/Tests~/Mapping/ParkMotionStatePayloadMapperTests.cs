using System;
using NUnit.Framework;
using UnoChessShared.ParkDomain.Enums;
using UnoChessShared.ParkDomain.Model.Motion;
using UnoChessShared.ParkDomain.Model.Space;
using UnoChessShared.Protocol.Mapping;
using UnoChessShared.Protocol.Payloads.Park;
using UnoChessShared.Protocol.Tests.Support;

namespace UnoChessShared.Protocol.Tests.Mapping
{
    /// <summary>
    /// A unit test for <see cref="ParkMotionStatePayloadMapper"/>.
    /// </summary>
    [TestFixture]
    public sealed class ParkMotionStatePayloadMapperTests
    {
        private static readonly DateTimeOffset Start = new DateTimeOffset(
            2026,
            1,
            1,
            0,
            0,
            0,
            TimeSpan.Zero
        );

        private static readonly ParkMotionState Dashing = new ParkMotionState(
            new ParkPosition(1.5f, -2f),
            Start.AddTicks(1),
            new ParkDirection(3),
            true,
            true,
            ParkDiscreteActionKind.Dash,
            new ParkDirection(9),
            Start.AddTicks(2),
            Start.AddTicks(3)
        );

        [Test]
        [Category(TestCategory.Success)]
        public void ToWire_CopiesEveryField()
        {
            var payload = ParkMotionStatePayloadMapper.ToWire(Dashing);

            Assert.That((payload.OriginX, payload.OriginZ), Is.EqualTo((1.5f, -2f)));
            Assert.That(payload.StartedAt, Is.EqualTo(Start.UtcTicks + 1));
            Assert.That(
                (payload.Heading, payload.DiscreteActionDirection),
                Is.EqualTo(((byte)3, (byte)9))
            );
            Assert.That((payload.IsMoving, payload.IsRunning), Is.EqualTo((true, true)));
            Assert.That(payload.DiscreteAction, Is.EqualTo((byte)1));
            Assert.That(
                (payload.DashReadyAt, payload.JumpReadyAt),
                Is.EqualTo((Start.UtcTicks + 2, Start.UtcTicks + 3))
            );
        }

        [Test]
        [Category(TestCategory.Success)]
        public void RoundTrip_KeepsEveryFieldToTheTick()
        {
            Assert.That(
                ParkMotionStatePayloadMapper.ToDomain(ParkMotionStatePayloadMapper.ToWire(Dashing)),
                Is.EqualTo(Dashing)
            );
        }

        [Test]
        [Category(TestCategory.Exception)]
        public void ToWire_Null_Throws()
        {
            Assert.Throws<ArgumentNullException>(() =>
                ParkMotionStatePayloadMapper.ToWire((ParkMotionState)null)
            );
        }

        [Test]
        [Category(TestCategory.Exception)]
        public void ToDomain_Null_Throws()
        {
            Assert.Throws<ArgumentNullException>(() =>
                ParkMotionStatePayloadMapper.ToDomain((ParkMotionStatePayload)null)
            );
        }
    }
}
