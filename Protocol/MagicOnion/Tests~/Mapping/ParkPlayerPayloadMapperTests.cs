using System;
using MessagePack;
using NUnit.Framework;
using UnoChessShared.ParkDomain.Model.Motion;
using UnoChessShared.ParkDomain.Model.Player;
using UnoChessShared.ParkDomain.Model.Space;
using UnoChessShared.Protocol.Mapping;
using UnoChessShared.Protocol.Payloads.Park;
using UnoChessShared.Protocol.Tests.Support;

namespace UnoChessShared.Protocol.Tests.Mapping
{
    /// <summary>
    /// A unit test for <see cref="ParkPlayerPayloadMapper"/>.
    /// </summary>
    [TestFixture]
    public sealed class ParkPlayerPayloadMapperTests
    {
        private static readonly ParkMember Member = new ParkMember(
            "p1",
            "nick",
            "knight",
            ParkMotionState.StandingAt(
                new ParkPosition(1.5f, -2f),
                new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero)
            )
        );

        [Test]
        [Category(TestCategory.Success)]
        public void ToWire_CopiesEveryField()
        {
            var payload = ParkPlayerPayloadMapper.ToWire(Member);

            Assert.That(payload.PlayerId, Is.EqualTo("p1"));
            Assert.That(payload.Nickname, Is.EqualTo("nick"));
            Assert.That(payload.CharacterId, Is.EqualTo("knight"));
            Assert.That(
                ParkMotionStatePayloadMapper.ToDomain(payload.Motion),
                Is.EqualTo(Member.Motion)
            );
        }

        [Test]
        [Category(TestCategory.Success)]
        public void Member_RoundTripsThroughMessagePack()
        {
            var bytes = MessagePackSerializer.Serialize(ParkPlayerPayloadMapper.ToWire(Member));

            var back = ParkPlayerPayloadMapper.ToDomain(
                MessagePackSerializer.Deserialize<ParkPlayerPayload>(bytes)
            );

            Assert.That(back, Is.EqualTo(Member));
        }

        [Test]
        [Category(TestCategory.Exception)]
        public void ToWire_Null_Throws()
        {
            Assert.Throws<ArgumentNullException>(() =>
                ParkPlayerPayloadMapper.ToWire((ParkMember)null)
            );
        }

        [Test]
        [Category(TestCategory.Exception)]
        public void ToDomain_Null_Throws()
        {
            Assert.Throws<ArgumentNullException>(() =>
                ParkPlayerPayloadMapper.ToDomain((ParkPlayerPayload)null)
            );
        }
    }
}
