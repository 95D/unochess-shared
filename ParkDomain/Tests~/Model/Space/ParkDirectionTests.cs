using System;
using NUnit.Framework;
using UnoChessShared.ParkDomain.Model.Space;
using UnoChessShared.ParkDomain.Spec;
using UnoChessShared.ParkDomain.Tests.Support;

namespace UnoChessShared.ParkDomain.Tests.Model.Space
{
    /// <summary>
    /// A unit test for <see cref="ParkDirection"/>.
    /// </summary>
    [TestFixture]
    public sealed class ParkDirectionTests
    {
        [TestCase(1f, 0f, 0)]
        [TestCase(0f, 1f, 4)]
        [TestCase(-1f, 0f, 8)]
        [TestCase(0f, -1f, 12)]
        [Category(TestCategory.Success)]
        public void FromVector_OnAnAxis_PicksThatAxis(float x, float z, int index)
        {
            Assert.That(ParkDirection.FromVector(x, z).Index, Is.EqualTo(index));
        }

        [TestCase(11.0, 0)]
        [TestCase(12.0, 1)]
        [TestCase(-11.0, 0)]
        [TestCase(-12.0, 15)]
        [Category(TestCategory.Success)]
        public void FromVector_BetweenTwoDirections_PicksTheNearest(double degrees, int index)
        {
            var radians = degrees * Math.PI / 180;

            Assert.That(
                ParkDirection.FromVector((float)Math.Cos(radians), (float)Math.Sin(radians)).Index,
                Is.EqualTo(index)
            );
        }

        [Test]
        [Category(TestCategory.Success)]
        public void XZ_OnTheAxes_AreExact()
        {
            Assert.That((new ParkDirection(4).X, new ParkDirection(4).Z), Is.EqualTo((0f, 1f)));
            Assert.That((new ParkDirection(8).X, new ParkDirection(8).Z), Is.EqualTo((-1f, 0f)));
        }

        [Test]
        [Category(TestCategory.Exception)]
        public void FromVector_WithoutAHeading_Throws()
        {
            Assert.Throws<ArgumentException>(() => ParkDirection.FromVector(0f, 0f));
        }

        [Test]
        [Category(TestCategory.Exception)]
        public void Constructor_OutOfRange_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                new ParkDirection(ParkRules.DirectionCount)
            );
        }
    }
}
