using NUnit.Framework;
using UnoChessShared.BattleDomain.Spec;
using UnoChessShared.Protocol.Mapping;
using UnoChessShared.Protocol.Payloads.Battle.Model;
using UnoChessShared.Protocol.Tests.Support;

namespace UnoChessShared.Protocol.Tests.Mapping
{
    /// <summary>
    /// A unit test for <see cref="CustomRulesPayloadMapper"/>.
    /// </summary>
    [TestFixture]
    [Category(TestCategory.Success)]
    public sealed class CustomRulesPayloadMapperTests
    {
        [Test]
        public void ToDomain_CarriesEveryOverride()
        {
            var custom = new CustomRulesPayload
            {
                IsCastlingEnabled = false,
                IsEnPassantEnabled = true,
                HomeRanks = 3,
                IsBudgetOptional = true,
            };

            var overrides = CustomRulesPayloadMapper.ToDomain(custom);

            Assert.That(overrides, Is.EqualTo(new RuleOverrides(false, true, 3, true)));
        }

        [Test]
        public void ToDomain_KeepsUnsetOverridesNull()
        {
            var overrides = CustomRulesPayloadMapper.ToDomain(new CustomRulesPayload());

            Assert.That(overrides, Is.EqualTo(new RuleOverrides()));
        }

        [Test]
        public void ToDomain_Null_IsTheBaseRules()
        {
            Assert.That(CustomRulesPayloadMapper.ToDomain(null), Is.Null);
        }
    }
}
