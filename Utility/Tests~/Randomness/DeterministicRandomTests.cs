using System.Linq;
using NUnit.Framework;
using UnoChessShared.Utility.Randomness;
using UnoChessShared.Utility.Tests.Support;

namespace UnoChessShared.Utility.Tests.Randomness
{
    /// <summary>
    /// A unit test for <see cref="DeterministicRandom"/>.
    /// </summary>
    [TestFixture]
    [Category(TestCategory.Success)]
    public sealed class DeterministicRandomTests
    {
        private static uint[] Take(DeterministicRandom random, int count) =>
            Enumerable.Range(0, count).Select(_ => random.NextUInt()).ToArray();

        [Test]
        public void NextUInt_FollowsXorshift32()
        {
            Assert.That(
                Take(new DeterministicRandom(1), 3),
                Is.EqualTo(new uint[] { 270369, 67634689, 2647435461 })
            );
        }

        [Test]
        public void SameSeed_GivesSameSequence()
        {
            Assert.That(
                Take(new DeterministicRandom(42), 10),
                Is.EqualTo(Take(new DeterministicRandom(42), 10))
            );
        }

        [Test]
        public void ZeroSeed_StartsFromReplacementState()
        {
            Assert.That(
                Take(new DeterministicRandom(0), 3),
                Is.EqualTo(new uint[] { 1359758873, 3761132862, 2075758394 })
            );
        }

        [Test]
        public void Next_StaysBelowMax()
        {
            var random = new DeterministicRandom(7);

            Assert.That(Enumerable.Range(0, 100).Select(_ => random.Next(6)), Is.All.InRange(0, 5));
        }

        [Test]
        public void Shuffle_SameSeed_GivesSameOrder()
        {
            var first = Enumerable.Range(0, 20).ToList();
            var second = Enumerable.Range(0, 20).ToList();

            new DeterministicRandom(3).Shuffle(first);
            new DeterministicRandom(3).Shuffle(second);

            Assert.That(first, Is.EqualTo(second));
            Assert.That(first, Is.Not.EqualTo(Enumerable.Range(0, 20)));
        }

        [Test]
        public void Shuffle_KeepsEveryItem()
        {
            var items = Enumerable.Range(0, 20).ToList();

            new DeterministicRandom(5).Shuffle(items);

            Assert.That(items, Is.EquivalentTo(Enumerable.Range(0, 20)));
        }
    }
}
