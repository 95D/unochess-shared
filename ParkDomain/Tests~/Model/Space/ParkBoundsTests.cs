using NUnit.Framework;
using UnoChessShared.ParkDomain.Model.Space;
using UnoChessShared.ParkDomain.Tests.Support;

namespace UnoChessShared.ParkDomain.Tests.Model.Space
{
    /// <summary>
    /// A unit test for <see cref="ParkBounds"/>.
    /// </summary>
    [TestFixture]
    public sealed class ParkBoundsTests
    {
        private static readonly ParkBounds Bounds = new ParkBounds(-1f, 1f, -2f, 2f);

        [Test]
        [Category(TestCategory.Success)]
        public void Clamp_OutsideTheBounds_ReturnsTheNearestEdgePoint()
        {
            Assert.That(
                Bounds.Clamp(new ParkPosition(5f, -5f)),
                Is.EqualTo(new ParkPosition(1f, -2f))
            );
        }

        [Test]
        [Category(TestCategory.Success)]
        public void Clamp_InsideTheBounds_ReturnsThePointUnchanged()
        {
            Assert.That(
                Bounds.Clamp(new ParkPosition(0.5f, 1f)),
                Is.EqualTo(new ParkPosition(0.5f, 1f))
            );
        }
    }
}
