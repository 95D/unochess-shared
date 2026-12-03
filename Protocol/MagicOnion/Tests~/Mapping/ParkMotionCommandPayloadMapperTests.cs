using System;
using System.IO;
using NUnit.Framework;
using UnoChessShared.ParkDomain.Model.Motion;
using UnoChessShared.ParkDomain.Model.Space;
using UnoChessShared.ParkDomain.Spec;
using UnoChessShared.Protocol.Mapping;
using UnoChessShared.Protocol.Payloads.Park;
using UnoChessShared.Protocol.Tests.Support;

namespace UnoChessShared.Protocol.Tests.Mapping
{
    /// <summary>
    /// A unit test for <see cref="ParkMotionCommandPayloadMapper"/>.
    /// </summary>
    [TestFixture]
    public sealed class ParkMotionCommandPayloadMapperTests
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

        [Test]
        [Category(TestCategory.Success)]
        public void RoundTrip_KeepsEveryFieldToTheTick()
        {
            var command = ParkMotionCommand.Move(new ParkDirection(5), true, Start.AddTicks(7));

            Assert.That(
                ParkMotionCommandPayloadMapper.ToDomain(
                    ParkMotionCommandPayloadMapper.ToWire(command)
                ),
                Is.EqualTo(command)
            );
        }

        [Test]
        [Category(TestCategory.Exception)]
        public void ToDomain_OutOfRangeDirection_Throws()
        {
            var payload = ParkMotionCommandPayloadMapper.ToWire(
                ParkMotionCommand.Dash(new ParkDirection(0), Start)
            );
            payload.Direction = (byte)ParkRules.DirectionCount;

            Assert.Throws<ArgumentOutOfRangeException>(() =>
                ParkMotionCommandPayloadMapper.ToDomain(payload)
            );
        }

        [Test]
        [Category(TestCategory.Exception)]
        public void ToDomain_UnknownKind_Throws()
        {
            var payload = ParkMotionCommandPayloadMapper.ToWire(
                ParkMotionCommand.Dash(new ParkDirection(0), Start)
            );
            payload.Kind = 99;

            Assert.Throws<InvalidDataException>(() =>
                ParkMotionCommandPayloadMapper.ToDomain(payload)
            );
        }

        [Test]
        [Category(TestCategory.Exception)]
        public void ToWire_Null_Throws()
        {
            Assert.Throws<ArgumentNullException>(() =>
                ParkMotionCommandPayloadMapper.ToWire((ParkMotionCommand)null)
            );
        }

        [Test]
        [Category(TestCategory.Exception)]
        public void ToDomain_Null_Throws()
        {
            Assert.Throws<ArgumentNullException>(() =>
                ParkMotionCommandPayloadMapper.ToDomain((ParkMotionCommandPayload)null)
            );
        }
    }
}
