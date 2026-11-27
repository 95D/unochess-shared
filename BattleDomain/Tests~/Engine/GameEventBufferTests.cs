using System;
using System.Linq;
using NUnit.Framework;
using UnoChessShared.BattleDomain.Engine;
using UnoChessShared.BattleDomain.Enums;
using UnoChessShared.BattleDomain.Event;
using UnoChessShared.BattleDomain.Tests.Support;

namespace UnoChessShared.BattleDomain.Tests.Engine
{
    /// <summary>
    /// A unit test for <see cref="GameEventBuffer"/>.
    /// </summary>
    [TestFixture]
    public sealed class GameEventBufferTests
    {
        private static void EmitTurnStarted(GameEventBuffer buffer, int count)
        {
            for (var i = 0; i < count; i++)
                buffer.Emit(seq => new TurnStartedEvent(seq, 1, PlayerColor.White));
        }

        [Test]
        [Category(TestCategory.Success)]
        public void Flush_ReturnsEventsInOrderWithSeqFromOne()
        {
            var buffer = new GameEventBuffer();
            EmitTurnStarted(buffer, 3);

            var events = buffer.Flush();

            Assert.That(events.Select(e => e.Seq), Is.EqualTo(new long[] { 1, 2, 3 }));
            Assert.That(buffer.LastSeq, Is.EqualTo(3));
        }

        [Test]
        [Category(TestCategory.Success)]
        public void Flush_ContinuesSeqAcrossBatchesAndEmptiesBuffer()
        {
            var buffer = new GameEventBuffer();
            EmitTurnStarted(buffer, 2);
            var first = buffer.Flush();

            EmitTurnStarted(buffer, 2);
            var second = buffer.Flush();

            Assert.That(first, Has.Length.EqualTo(2));
            Assert.That(second.Select(e => e.Seq), Is.EqualTo(new long[] { 3, 4 }));
            Assert.That(buffer.Flush(), Is.Empty);
        }

        [Test]
        [Category(TestCategory.Success)]
        public void Discard_DropsEventsAndRollsSeqBack()
        {
            var buffer = new GameEventBuffer();
            EmitTurnStarted(buffer, 2);
            buffer.Flush();

            EmitTurnStarted(buffer, 3);
            buffer.Discard();

            Assert.That(buffer.LastSeq, Is.EqualTo(2));
            EmitTurnStarted(buffer, 1);
            var events = buffer.Flush();
            Assert.That(events.Select(e => e.Seq), Is.EqualTo(new long[] { 3 }));
        }

        [Test]
        [Category(TestCategory.Success)]
        public void LastSeq_IsUnchangedUntilFlush()
        {
            var buffer = new GameEventBuffer();
            EmitTurnStarted(buffer, 2);

            Assert.That(buffer.LastSeq, Is.EqualTo(0));
        }

        [Test]
        [Category(TestCategory.Success)]
        public void RequireEmpty_AfterFlushOrDiscard_Passes()
        {
            var buffer = new GameEventBuffer();
            EmitTurnStarted(buffer, 2);
            buffer.Flush();
            Assert.DoesNotThrow(buffer.RequireEmpty);

            EmitTurnStarted(buffer, 1);
            buffer.Discard();
            Assert.DoesNotThrow(buffer.RequireEmpty);
        }

        [Test]
        [Category(TestCategory.Exception)]
        public void RequireEmpty_WithUncommittedEvents_Throws()
        {
            var buffer = new GameEventBuffer();
            EmitTurnStarted(buffer, 1);
            buffer.Flush();
            EmitTurnStarted(buffer, 2);

            var ex = Assert.Throws<InvalidOperationException>(buffer.RequireEmpty);
            Assert.That(ex.Message, Does.Contain("events 2 to 3"));
        }
    }
}
