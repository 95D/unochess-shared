using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnoChessShared.BattleDomain.Event;
using UnoChessShared.BattleDomain.Spec;
using UnoChessShared.Protocol.Mapping;
using UnoChessShared.Protocol.Payloads.Battle.Event;
using UnoChessShared.Protocol.Tests.Support;

namespace UnoChessShared.Protocol.Tests.Mapping
{
    /// <summary>
    /// A unit test for <see cref="GameEventPayloadMapper"/>.
    /// </summary>
    [TestFixture]
    public sealed class GameEventPayloadMapperTests
    {
        [Test]
        [Category(TestCategory.Exception)]
        public void ToWire_Null_Throws()
        {
            Assert.Throws<ArgumentNullException>(() =>
                GameEventPayloadMapper.ToWire((GameEvent)null)
            );
        }

        [Test]
        [Category(TestCategory.Exception)]
        public void ToDomain_Null_Throws()
        {
            Assert.Throws<ArgumentNullException>(() =>
                GameEventPayloadMapper.ToDomain((GameEventPayload)null)
            );
        }

        [Test]
        [Category(TestCategory.Success)]
        public void NullEventList_ReadsAsEmpty()
        {
            Assert.That(GameEventPayloadMapper.ToWire((IReadOnlyList<GameEvent>)null), Is.Empty);
            Assert.That(
                GameEventPayloadMapper.ToDomain((IReadOnlyList<GameEventPayload>)null),
                Is.Empty
            );
        }

        [Test]
        [Category(TestCategory.Success)]
        public void MissingPiecesInPayload_ReadAsEmpty()
        {
            var payload = new GameStartedEventPayload
            {
                Seq = 1,
                Pieces = null,
                Constraints = ConstraintsPayloadMapper.ToWire(new ConstraintSpec()),
            };

            var started = (GameStartedEvent)GameEventPayloadMapper.ToDomain(payload);

            Assert.That(started.Pieces, Is.Empty);
        }
    }
}
