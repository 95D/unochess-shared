using System;
using NUnit.Framework;
using UnoChessShared.BattleDomain.Enums;
using UnoChessShared.BattleDomain.Rule;
using UnoChessShared.BattleDomain.Tests.Support;

namespace UnoChessShared.BattleDomain.Tests.Rule
{
    /// <summary>
    /// A unit test for <see cref="PlayerColorRules"/>.
    /// </summary>
    [TestFixture]
    public sealed class PlayerColorRulesTests
    {
        [TestCase(PlayerColor.Black, PlayerColor.White)]
        [TestCase(PlayerColor.White, PlayerColor.Black)]
        [Category(TestCategory.Success)]
        public void Opponent_IsOtherSide(PlayerColor color, PlayerColor expected)
        {
            Assert.That(color.Opponent(), Is.EqualTo(expected));
        }

        [Test]
        [Category(TestCategory.Exception)]
        public void Opponent_OfNoSide_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => PlayerColor.None.Opponent());
        }
    }
}
