using System;
using System.IO;
using NUnit.Framework;
using UnoChessShared.BattleDomain.Spec;
using UnoChessShared.Protocol.Mapping;
using UnoChessShared.Protocol.Tests.Support;

namespace UnoChessShared.Protocol.Tests.Mapping
{
    /// <summary>
    /// A unit test for <see cref="ConstraintsPayloadMapper"/>.
    /// </summary>
    [TestFixture]
    public sealed class ConstraintsPayloadMapperTests
    {
        [Test]
        [Category(TestCategory.Success)]
        public void Constraints_RoundTrip()
        {
            var constraints = new ConstraintSpec { HomeRanks = 3, IsCastlingEnabled = false };

            var back = ConstraintsPayloadMapper.ToDomain(
                ConstraintsPayloadMapper.ToWire(constraints)
            );

            Assert.That(back, Is.EqualTo(constraints));
        }

        [Test]
        [Category(TestCategory.Exception)]
        public void ConstraintsWithoutOwnershipLimits_Throw()
        {
            var payload = ConstraintsPayloadMapper.ToWire(new ConstraintSpec());
            payload.OwnershipLimits = null;

            Assert.Throws<InvalidDataException>(() => ConstraintsPayloadMapper.ToDomain(payload));
        }

        [TestCase(ConstraintSpec.MinHomeRanks - 1)]
        [TestCase(ConstraintSpec.MaxHomeRanks + 1)]
        [Category(TestCategory.Exception)]
        public void ConstraintsWithHomeRanksOutOfRange_Throw(int homeRanks)
        {
            var payload = ConstraintsPayloadMapper.ToWire(new ConstraintSpec());
            payload.HomeRanks = homeRanks;

            Assert.Throws<InvalidDataException>(() => ConstraintsPayloadMapper.ToDomain(payload));
        }

        [Test]
        [Category(TestCategory.Exception)]
        public void ToWire_Null_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => ConstraintsPayloadMapper.ToWire(null));
        }

        [Test]
        [Category(TestCategory.Exception)]
        public void ToDomain_Null_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => ConstraintsPayloadMapper.ToDomain(null));
        }
    }
}
