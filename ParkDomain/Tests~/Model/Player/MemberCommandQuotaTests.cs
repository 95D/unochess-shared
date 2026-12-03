using System;
using NUnit.Framework;
using UnoChessShared.ParkDomain.Model.Player;
using UnoChessShared.ParkDomain.Spec;
using UnoChessShared.ParkDomain.Tests.Support;

namespace UnoChessShared.ParkDomain.Tests.Model.Player
{
    /// <summary>
    /// A unit test for <see cref="MemberCommandQuota"/>.
    /// </summary>
    [TestFixture]
    public sealed class MemberCommandQuotaTests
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

        private static MemberCommandQuota Emptied()
        {
            var quota = MemberCommandQuota.Full(Start);
            for (var i = 0; i < ParkRules.MaxCommandsPerSecond; i++)
                quota.TryTake(out quota);
            return quota;
        }

        [Test]
        [Category(TestCategory.Success)]
        public void RefilledAt_RefillsNoMoreThanOneSecondOfCommands()
        {
            Assert.That(
                Emptied().RefilledAt(Start.AddMinutes(1)).Commands,
                Is.EqualTo(ParkRules.MaxCommandsPerSecond)
            );
        }

        [Test]
        [Category(TestCategory.Success)]
        public void RefilledAt_BackInTime_RefillsNothing()
        {
            var emptied = Emptied();

            Assert.That(emptied.RefilledAt(Start.AddSeconds(-10)), Is.EqualTo(emptied));
        }

        [Test]
        [Category(TestCategory.Failure)]
        public void TryTake_WithLessThanOneCommand_TakesNothing()
        {
            var emptied = Emptied();

            Assert.That(emptied.TryTake(out var rest), Is.False);
            Assert.That(rest, Is.EqualTo(emptied));
        }
    }
}
