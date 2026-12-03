using System;
using System.Linq;
using NUnit.Framework;
using UnoChessShared.ParkDomain.Engine;
using UnoChessShared.ParkDomain.Enums;
using UnoChessShared.ParkDomain.Event;
using UnoChessShared.ParkDomain.Model.Motion;
using UnoChessShared.ParkDomain.Model.Player;
using UnoChessShared.ParkDomain.Model.Result;
using UnoChessShared.ParkDomain.Model.Space;
using UnoChessShared.ParkDomain.Spec;
using UnoChessShared.ParkDomain.Tests.Support;

namespace UnoChessShared.ParkDomain.Tests.Engine
{
    /// <summary>
    /// A unit test for <see cref="ParkEngine"/>.
    /// </summary>
    [TestFixture]
    public sealed class ParkEngineTests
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

        private const string DefaultCharacter = "default";

        private static ParkProfile Profile(string playerId) =>
            new ParkProfile(playerId, playerId + "-nick", DefaultCharacter);

        private static ParkMotionCommand WalkEast(DateTimeOffset at) =>
            ParkMotionCommand.Move(East, false, at);

        private static PlayerMotionChangedEvent MotionChange(ParkResult result) =>
            result.Events.OfType<PlayerMotionChangedEvent>().Single();

        [Test]
        [Category(TestCategory.Success)]
        public void Enter_FirstTime_StandsAtSpawnWithTheOthers()
        {
            var engine = new ParkEngine();
            engine.Enter(Profile("a"), Start);

            var entered = engine.Enter(Profile("b"), Start);

            Assert.That(
                entered.Me,
                Is.EqualTo(
                    new ParkMember(
                        "b",
                        "b-nick",
                        DefaultCharacter,
                        ParkMotionState.StandingAt(ParkRules.Spawn, Start)
                    )
                )
            );
            Assert.That(entered.Others.Select(m => m.PlayerId), Is.EqualTo(new[] { "a" }));
            Assert.That(
                entered.Events,
                Is.EqualTo(new ParkEvent[] { new PlayerEnteredEvent(entered.Me) })
            );
        }

        [Test]
        [Category(TestCategory.Success)]
        public void Enter_AgainWhilePresent_StopsWhereItIsAndReplacesTheEntry()
        {
            var engine = new ParkEngine();
            var first = engine.Enter(Profile("a"), Start).Entry;
            engine.Command(first, WalkEast(Start), Start);

            var second = engine.Enter(Profile("a"), Start.AddSeconds(1));

            Assert.That(second.Me.Motion.IsMoving, Is.False);
            Assert.That(
                second.Me.Motion.PositionAt(Start.AddSeconds(5)),
                Is.EqualTo(new ParkPosition(ParkRules.WalkSpeed, 0f))
            );
            Assert.That(second.Entry, Is.Not.EqualTo(first));
            Assert.That(engine.Members, Has.Count.EqualTo(1));
        }

        [Test]
        [Category(TestCategory.Success)]
        public void Enter_WithinRetention_RestoresWhereThePlayerLeft()
        {
            var engine = new ParkEngine();
            var entry = engine.Enter(Profile("a"), Start).Entry;
            engine.Command(entry, WalkEast(Start), Start);
            engine.Leave(entry, Start.AddSeconds(1));

            var back = engine.Enter(Profile("a"), Start.AddSeconds(1) + ParkRules.StayRetention);

            Assert.That(
                back.Me.Motion.Origin,
                Is.EqualTo(new ParkPosition(ParkRules.WalkSpeed, 0f))
            );
        }

        [Test]
        [Category(TestCategory.Success)]
        public void Enter_AfterLeavingWithTheClockBehind_CountsTheRetentionFromTheLastCommand()
        {
            var engine = new ParkEngine();
            var entry = engine.Enter(Profile("a"), Start).Entry;
            var lastCommandAt = Start.AddSeconds(1);
            engine.Command(entry, WalkEast(Start), Start);
            engine.Command(entry, ParkMotionCommand.Stop(lastCommandAt), lastCommandAt);
            engine.Leave(entry, lastCommandAt - ParkRules.StayRetention);

            var back = engine.Enter(Profile("a"), lastCommandAt + ParkRules.StayRetention);

            Assert.That(
                back.Me.Motion.Origin,
                Is.EqualTo(new ParkPosition(ParkRules.WalkSpeed, 0f))
            );
        }

        [Test]
        [Category(TestCategory.Success)]
        public void Enter_AfterRetention_StandsAtSpawn()
        {
            var engine = new ParkEngine();
            var entry = engine.Enter(Profile("a"), Start).Entry;
            engine.Command(entry, WalkEast(Start), Start);
            engine.Leave(entry, Start.AddSeconds(1));

            var back = engine.Enter(
                Profile("a"),
                Start.AddSeconds(1) + ParkRules.StayRetention + TimeSpan.FromSeconds(1)
            );

            Assert.That(back.Me.Motion.Origin, Is.EqualTo(ParkRules.Spawn));
        }

        [Test]
        [Category(TestCategory.Success)]
        public void Enter_WhenFull_LetsAPresentPlayerEnterAgain()
        {
            var engine = new ParkEngine();
            for (var i = 0; i < ParkRules.Capacity; i++)
                engine.Enter(Profile("p" + i), Start);

            var again = engine.Enter(Profile("p0"), Start);

            Assert.That(again.IsSuccess, Is.True);
        }

        [Test]
        [Category(TestCategory.Success)]
        public void Command_WithinTheTrustedDelay_ConfirmsTheClientTimeAsPredicted()
        {
            var engine = new ParkEngine();
            var entry = engine.Enter(Profile("a"), Start).Entry;
            var predicted = engine.FindMember("a").Motion;
            var commands = new[]
            {
                WalkEast(Start.AddSeconds(1)),
                ParkMotionCommand.Move(North, true, Start.AddSeconds(2)),
                ParkMotionCommand.Dash(East, Start.AddSeconds(3)),
                ParkMotionCommand.Stop(Start.AddSeconds(4)),
            };

            foreach (var command in commands)
            {
                predicted = predicted.Apply(command, command.IssuedAt);
                var arrival = command.IssuedAt + ParkRules.MaxCommandDelay;

                var result = engine.Command(entry, command, arrival);

                Assert.That(
                    result.Events,
                    Is.EqualTo(
                        new ParkEvent[] { new PlayerMotionChangedEvent("a", predicted, false) }
                    ),
                    command.ToString()
                );
            }
        }

        [Test]
        [Category(TestCategory.Success)]
        public void Command_FromTheFuture_IsConfirmedNow()
        {
            var engine = new ParkEngine();
            var entry = engine.Enter(Profile("a"), Start).Entry;

            var change = MotionChange(
                engine.Command(entry, WalkEast(Start.AddSeconds(5)), Start.AddSeconds(1))
            );

            Assert.That(change.Motion.StartedAt, Is.EqualTo(Start.AddSeconds(1)));
            Assert.That(change.IsTimeAdjusted, Is.True);
        }

        [Test]
        [Category(TestCategory.Success)]
        public void Command_PastTheTrustedDelay_IsConfirmedAtTheDelayLimit()
        {
            var engine = new ParkEngine();
            var entry = engine.Enter(Profile("a"), Start).Entry;
            var now = Start.AddSeconds(5);

            var change = MotionChange(engine.Command(entry, WalkEast(Start.AddSeconds(1)), now));

            Assert.That(change.Motion.StartedAt, Is.EqualTo(now - ParkRules.MaxCommandDelay));
            Assert.That(change.IsTimeAdjusted, Is.True);
        }

        [Test]
        [Category(TestCategory.Success)]
        public void Command_OlderThanTheCurrentMotion_IsConfirmedAtItsStart()
        {
            var engine = new ParkEngine();
            var entry = engine.Enter(Profile("a"), Start).Entry;
            engine.Command(entry, WalkEast(Start.AddSeconds(1)), Start.AddSeconds(1));

            var turn = ParkMotionCommand.Move(North, false, Start.AddSeconds(0.9));
            var change = MotionChange(engine.Command(entry, turn, Start.AddSeconds(1)));

            Assert.That(change.Motion.StartedAt, Is.EqualTo(Start.AddSeconds(1)));
            Assert.That(change.IsTimeAdjusted, Is.True);
        }

        [Test]
        [Category(TestCategory.Success)]
        public void ChangeCharacter_ToANewCharacter_EmitsTheChange()
        {
            var engine = new ParkEngine();
            var entry = engine.Enter(Profile("a"), Start).Entry;

            var result = engine.ChangeCharacter(entry, "knight");

            Assert.That(
                result.Events,
                Is.EqualTo(new ParkEvent[] { new PlayerCharacterChangedEvent("a", "knight") })
            );
            Assert.That(engine.FindMember("a").CharacterId, Is.EqualTo("knight"));
        }

        [Test]
        [Category(TestCategory.Success)]
        public void ChangeCharacter_ToTheSameCharacter_EmitsNothing()
        {
            var engine = new ParkEngine();
            var entry = engine.Enter(Profile("a"), Start).Entry;

            var result = engine.ChangeCharacter(entry, DefaultCharacter);

            Assert.That(result.IsSuccess, Is.True);
            Assert.That(result.Events, Is.Empty);
        }

        [Test]
        [Category(TestCategory.Success)]
        public void Leave_RemovesThePlayerAndEmitsTheDeparture()
        {
            var engine = new ParkEngine();
            var entry = engine.Enter(Profile("a"), Start).Entry;

            var result = engine.Leave(entry, Start);

            Assert.That(result.Events, Is.EqualTo(new ParkEvent[] { new PlayerLeftEvent("a") }));
            Assert.That(engine.FindMember("a"), Is.Null);
        }

        [Test]
        [Category(TestCategory.Failure)]
        public void Enter_WhenFull_IsParkFull()
        {
            var engine = new ParkEngine();
            for (var i = 0; i < ParkRules.Capacity; i++)
                engine.Enter(Profile("p" + i), Start);

            var result = engine.Enter(Profile("late"), Start);

            Assert.That(result.Rejection, Is.EqualTo(ParkRejection.ParkFull));
            Assert.That(engine.FindMember("late"), Is.Null);
        }

        [Test]
        [Category(TestCategory.Failure)]
        public void Command_DashAfterLeavingAndReturning_IsStillCoolingDown()
        {
            var engine = new ParkEngine();
            var entry = engine.Enter(Profile("a"), Start).Entry;
            engine.Command(entry, ParkMotionCommand.Dash(North, Start), Start);
            var afterTheDash = Start + ParkRules.DashDuration;
            engine.Leave(entry, afterTheDash);
            var back = engine.Enter(Profile("a"), afterTheDash).Entry;

            var result = engine.Command(
                back,
                ParkMotionCommand.Dash(North, afterTheDash),
                afterTheDash
            );

            Assert.That(result.Rejection, Is.EqualTo(ParkRejection.CoolingDown));
        }

        [Test]
        [Category(TestCategory.Failure)]
        public void Command_DuringADash_IsBusyAndKeepsTheMotion()
        {
            var engine = new ParkEngine();
            var entry = engine.Enter(Profile("a"), Start).Entry;
            engine.Command(entry, ParkMotionCommand.Dash(North, Start), Start);
            var dashing = engine.FindMember("a").Motion;

            var result = engine.Command(
                entry,
                WalkEast(Start.AddSeconds(0.1)),
                Start.AddSeconds(0.1)
            );

            Assert.That(result.Rejection, Is.EqualTo(ParkRejection.Busy));
            Assert.That(engine.FindMember("a").Motion, Is.EqualTo(dashing));
        }

        [Test]
        [Category(TestCategory.Failure)]
        public void Command_OverMaxCommandsPerSecond_IsRateLimitedCountingRejectedOnes()
        {
            var engine = new ParkEngine();
            var entry = engine.Enter(Profile("a"), Start).Entry;
            for (var i = 0; i < ParkRules.MaxCommandsPerSecond; i++)
                engine.Command(entry, ParkMotionCommand.Dash(North, Start), Start);

            var result = engine.Command(entry, WalkEast(Start), Start);

            Assert.That(result.Rejection, Is.EqualTo(ParkRejection.RateLimited));
        }

        [Test]
        [Category(TestCategory.Failure)]
        public void Command_WithAReplacedEntry_IsNotInPark()
        {
            var engine = new ParkEngine();
            var old = engine.Enter(Profile("a"), Start).Entry;
            engine.Enter(Profile("a"), Start);

            var result = engine.Command(old, WalkEast(Start), Start);

            Assert.That(result.Rejection, Is.EqualTo(ParkRejection.NotInPark));
        }

        [Test]
        [Category(TestCategory.Failure)]
        public void Command_AfterLeaving_IsNotInPark()
        {
            var engine = new ParkEngine();
            var entry = engine.Enter(Profile("a"), Start).Entry;
            engine.Leave(entry, Start);

            var result = engine.Command(entry, WalkEast(Start), Start);

            Assert.That(result.Rejection, Is.EqualTo(ParkRejection.NotInPark));
        }

        [Test]
        [Category(TestCategory.Failure)]
        public void ChangeCharacter_WithAReplacedEntry_IsNotInPark()
        {
            var engine = new ParkEngine();
            var old = engine.Enter(Profile("a"), Start).Entry;
            engine.Enter(Profile("a"), Start);

            var result = engine.ChangeCharacter(old, "knight");

            Assert.That(result.Rejection, Is.EqualTo(ParkRejection.NotInPark));
            Assert.That(engine.FindMember("a").CharacterId, Is.EqualTo(DefaultCharacter));
        }

        [Test]
        [Category(TestCategory.Failure)]
        public void Leave_WithAReplacedEntry_IsNotInPark()
        {
            var engine = new ParkEngine();
            var old = engine.Enter(Profile("a"), Start).Entry;
            engine.Enter(Profile("a"), Start);

            var result = engine.Leave(old, Start);

            Assert.That(result.Rejection, Is.EqualTo(ParkRejection.NotInPark));
            Assert.That(engine.FindMember("a"), Is.Not.Null);
        }

        [Test]
        [Category(TestCategory.Exception)]
        public void Enter_WithoutAProfile_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => new ParkEngine().Enter(null, Start));
        }

        [Test]
        [Category(TestCategory.Exception)]
        public void Enter_WithoutAPlayerId_Throws()
        {
            Assert.Throws<ArgumentException>(() => new ParkEngine().Enter(Profile(""), Start));
        }

        [Test]
        [Category(TestCategory.Exception)]
        public void Enter_WithoutACharacterId_Throws()
        {
            Assert.Throws<ArgumentException>(() =>
                new ParkEngine().Enter(new ParkProfile("a", "a-nick", ""), Start)
            );
        }

        [Test]
        [Category(TestCategory.Exception)]
        public void Command_WithoutAnEntry_Throws()
        {
            Assert.Throws<ArgumentNullException>(() =>
                new ParkEngine().Command(null, WalkEast(Start), Start)
            );
        }

        [Test]
        [Category(TestCategory.Exception)]
        public void Command_WithoutACommand_Throws()
        {
            var engine = new ParkEngine();
            var entry = engine.Enter(Profile("a"), Start).Entry;

            Assert.Throws<ArgumentNullException>(() => engine.Command(entry, null, Start));
        }

        [Test]
        [Category(TestCategory.Exception)]
        public void ChangeCharacter_WithoutACharacterId_Throws()
        {
            var engine = new ParkEngine();
            var entry = engine.Enter(Profile("a"), Start).Entry;

            Assert.Throws<ArgumentException>(() => engine.ChangeCharacter(entry, ""));
        }
    }
}
