using System;
using NUnit.Framework;
using UnoChessShared.BattleDomain.Enums;
using UnoChessShared.Protocol.Mapping;
using UnoChessShared.Protocol.Tests.Support;

namespace UnoChessShared.Protocol.Tests.Mapping
{
    /// <summary>
    /// A unit test for <see cref="CommandRejectionErrorCodeTable"/>.
    /// </summary>
    [TestFixture]
    [Category(TestCategory.Success)]
    public sealed class CommandRejectionErrorCodeTableTests
    {
        [Test]
        public void EveryRejection_MapsToTheCodeOfTheSameName()
        {
            var rejections = (CommandRejection[])Enum.GetValues(typeof(CommandRejection));

            foreach (var rejection in rejections)
                Assert.That(
                    CommandRejectionErrorCodeTable.ToErrorCode(rejection).ToString(),
                    Is.EqualTo(rejection.ToString())
                );
        }
    }
}
