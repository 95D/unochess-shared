using System;
using NUnit.Framework;
using UnoChessShared.ParkDomain.Enums;
using UnoChessShared.ParkDomain.Model.Motion;
using UnoChessShared.ParkDomain.Model.Space;
using UnoChessShared.ParkDomain.Spec;
using UnoChessShared.ParkDomain.Tests.Support;

namespace UnoChessShared.ParkDomain.Tests.Model.Motion
{
    /// <summary>
    /// A unit test for <see cref="ParkMotionState"/>, the motion simulation the server and client share.
    /// </summary>
    [TestFixture]
    public sealed class ParkMotionStateTests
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
        private static readonly ParkDirection East = new ParkDirection(0);
        private static readonly ParkDirection North = new ParkDirection(4);
        private static readonly ParkMotionState Standing = ParkMotionState.StandingAt(
            new ParkPosition(0f, 0f),
            Start
        );

        private static ParkMotionState Walking(ParkDirection heading, bool isRunning = false) =>
            Standing.Apply(ParkMotionCommand.Move(heading, isRunning, Start), Start);

        [Test]
        [Category(TestCategory.Success)]
        public void PositionAt_Walking_AdvancesAtWalkSpeed()
        {
            Assert.That(
                Walking(East).PositionAt(Start.AddSeconds(1)),
                Is.EqualTo(new ParkPosition(ParkRules.WalkSpeed, 0f))
            );
        }

        [Test]
        [Category(TestCategory.Success)]
        public void PositionAt_Running_AdvancesAtRunSpeed()
        {
            Assert.That(
                Walking(East, isRunning: true).PositionAt(Start.AddSeconds(1)),
                Is.EqualTo(new ParkPosition(ParkRules.RunSpeed, 0f))
            );
        }

        [Test]
        [Category(TestCategory.Success)]
        public void PositionAt_BeforeTheStart_StaysAtTheOrigin()
        {
            Assert.That(
                Walking(East).PositionAt(Start.AddSeconds(-1)),
                Is.EqualTo(new ParkPosition(0f, 0f))
            );
        }

        [Test]
        [Category(TestCategory.Success)]
        public void PositionAt_IntoAWall_SlidesAlongIt()
        {
            var nearTheEdge = ParkMotionState.StandingAt(
                new ParkPosition(ParkRules.Bounds.MaxX - 1f, 0f),
                Start
            );
            var northEast = new ParkDirection(2);
            var walking = nearTheEdge.Apply(ParkMotionCommand.Move(northEast, false, Start), Start);

            var position = walking.PositionAt(Start.AddSeconds(2));

            Assert.That(position.X, Is.EqualTo(ParkRules.Bounds.MaxX));
            Assert.That(
                position.Z,
                Is.EqualTo(2 * ParkRules.WalkSpeed * northEast.Z).Within(1e-5f)
            );
        }

        [Test]
        [Category(TestCategory.Success)]
        public void PositionAt_AfterADash_ResumesTheInterruptedMove()
        {
            var dashing = Walking(East).Apply(ParkMotionCommand.Dash(North, Start), Start);
            var dashEnd = Start + ParkRules.DashDuration;

            Assert.That(
                dashing.PositionAt(dashEnd),
                Is.EqualTo(new ParkPosition(0f, ParkRules.DashDistance))
            );
            Assert.That(
                dashing.PositionAt(dashEnd.AddSeconds(1)),
                Is.EqualTo(new ParkPosition(ParkRules.WalkSpeed, ParkRules.DashDistance))
            );
        }

        [Test]
        [Category(TestCategory.Success)]
        public void PositionAt_AfterAJumpFromStanding_StaysWhereItLands()
        {
            var jumping = Standing.Apply(ParkMotionCommand.Jump(North, Start), Start);

            Assert.That(
                jumping.PositionAt(Start.AddSeconds(5)),
                Is.EqualTo(new ParkPosition(0f, ParkRules.JumpDistance))
            );
        }

        [Test]
        [Category(TestCategory.Success)]
        public void Apply_Stop_StandsWhereItIsFacingTheHeading()
        {
            var at = Start.AddSeconds(1);

            var stopped = Walking(North).Apply(ParkMotionCommand.Stop(at), at);

            Assert.That(
                stopped.PositionAt(at.AddSeconds(10)),
                Is.EqualTo(new ParkPosition(0f, ParkRules.WalkSpeed))
            );
            Assert.That(stopped.Heading, Is.EqualTo(North));
        }

        [Test]
        [Category(TestCategory.Success)]
        public void StoppedAt_StandsWhereItIsAndKeepsTheCooldowns()
        {
            var dashing = Walking(East).Apply(ParkMotionCommand.Dash(North, Start), Start);
            var later = Start + ParkRules.DashDuration + TimeSpan.FromSeconds(1);

            var stopped = dashing.StoppedAt(later);

            Assert.That(
                stopped.PositionAt(later.AddSeconds(10)),
                Is.EqualTo(dashing.PositionAt(later))
            );
            Assert.That(stopped.DashReadyAt, Is.EqualTo(dashing.DashReadyAt));
        }

        [Test]
        [Category(TestCategory.Success)]
        public void Check_DashAfterItsCooldown_IsAllowed()
        {
            var dashing = Standing.Apply(ParkMotionCommand.Dash(North, Start), Start);
            var ready = Start + ParkRules.DashCooldown;

            Assert.That(
                dashing.Check(ParkMotionCommand.Dash(North, ready), ready),
                Is.EqualTo(ParkRejection.None)
            );
        }

        [Test]
        [Category(TestCategory.Failure)]
        public void Check_AnyCommandDuringADash_IsBusy()
        {
            var dashing = Standing.Apply(ParkMotionCommand.Dash(North, Start), Start);
            var during = Start + ParkRules.DashDuration - TimeSpan.FromTicks(1);

            Assert.That(
                dashing.Check(ParkMotionCommand.Move(East, false, during), during),
                Is.EqualTo(ParkRejection.Busy)
            );
            Assert.That(
                dashing.Check(ParkMotionCommand.Dash(East, during), during),
                Is.EqualTo(ParkRejection.Busy)
            );
            Assert.That(
                dashing.Check(ParkMotionCommand.Jump(East, during), during),
                Is.EqualTo(ParkRejection.Busy)
            );
        }

        [Test]
        [Category(TestCategory.Failure)]
        public void Check_DashWithinItsCooldown_IsCoolingDown()
        {
            var dashing = Standing.Apply(ParkMotionCommand.Dash(North, Start), Start);
            var cooling = Start + ParkRules.DashCooldown - TimeSpan.FromTicks(1);

            Assert.That(
                dashing.Check(ParkMotionCommand.Dash(North, cooling), cooling),
                Is.EqualTo(ParkRejection.CoolingDown)
            );
        }

        [Test]
        [Category(TestCategory.Failure)]
        public void Check_WithoutAKind_IsInvalidCommand()
        {
            var command = new ParkMotionCommand(ParkMotionCommandKind.None, East, false, Start);

            Assert.That(Standing.Check(command, Start), Is.EqualTo(ParkRejection.InvalidCommand));
        }

        [Test]
        [Category(TestCategory.Exception)]
        public void Apply_ARejectedCommand_Throws()
        {
            var command = new ParkMotionCommand(ParkMotionCommandKind.None, East, false, Start);

            Assert.Throws<InvalidOperationException>(() => Standing.Apply(command, Start));
        }
    }
}
