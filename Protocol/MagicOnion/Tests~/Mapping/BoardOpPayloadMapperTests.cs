using System;
using NUnit.Framework;
using UnoChessShared.BattleDomain.Model;
using UnoChessShared.Protocol.Mapping;
using UnoChessShared.Protocol.Payloads.Battle.Model;
using UnoChessShared.Protocol.Tests.Support;

namespace UnoChessShared.Protocol.Tests.Mapping
{
    /// <summary>
    /// A unit test for <see cref="BoardOpPayloadMapper"/>; its round trip is covered by <see cref="GameEventPayloadMapperTests"/>.
    /// </summary>
    [TestFixture]
    [Category(TestCategory.Exception)]
    public sealed class BoardOpPayloadMapperTests
    {
        [Test]
        public void ToWire_Null_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => BoardOpPayloadMapper.ToWire((BoardOp)null));
        }

        [Test]
        public void ToDomain_Null_Throws()
        {
            Assert.Throws<ArgumentNullException>(() =>
                BoardOpPayloadMapper.ToDomain((BoardOpPayload)null)
            );
        }
    }
}
