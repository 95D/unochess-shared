using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnoChessShared.BattleDomain.Enums;
using UnoChessShared.ParkDomain.Enums;
using UnoChessShared.Protocol.Mapping.IndexTables;
using UnoChessShared.Protocol.Tests.Support;

namespace UnoChessShared.Protocol.Tests.Mapping
{
    /// <summary>
    /// A unit test for the enum index tables.
    /// Every domain enum value has a wire id of its own and maps back to itself.
    /// </summary>
    [TestFixture]
    [Category(TestCategory.Success)]
    public sealed class IndexTableTests
    {
        private static void AssertRoundTrip<TEnum>(
            Func<TEnum, byte> toWire,
            Func<byte, TEnum> toDomain
        )
            where TEnum : struct, Enum
        {
            var values = (TEnum[])Enum.GetValues(typeof(TEnum));
            var ids = values.Select(toWire).ToList();

            Assert.That(ids, Is.Unique);
            Assert.That(ids.Select(toDomain), Is.EqualTo(values));
        }

        private static IEnumerable<TestCaseData> EveryTable()
        {
            yield return Case<ActionKind>(
                ActionKindIndexTable.ToWire,
                ActionKindIndexTable.ToDomain
            );
            yield return Case<BoardOpType>(
                BoardOpTypeIndexTable.ToWire,
                BoardOpTypeIndexTable.ToDomain
            );
            yield return Case<BudgetKind>(
                BudgetKindIndexTable.ToWire,
                BudgetKindIndexTable.ToDomain
            );
            yield return Case<CardKind>(CardKindIndexTable.ToWire, CardKindIndexTable.ToDomain);
            yield return Case<GameOverReason>(
                GameOverReasonIndexTable.ToWire,
                GameOverReasonIndexTable.ToDomain
            );
            yield return Case<PieceChannel>(
                PieceChannelIndexTable.ToWire,
                PieceChannelIndexTable.ToDomain
            );
            yield return Case<PieceType>(PieceTypeIndexTable.ToWire, PieceTypeIndexTable.ToDomain);
            yield return Case<PlayerColor>(
                PlayerColorIndexTable.ToWire,
                PlayerColorIndexTable.ToDomain
            );
            yield return Case<RevertDirection>(
                RevertDirectionIndexTable.ToWire,
                RevertDirectionIndexTable.ToDomain
            );
            yield return Case<TurnEndReason>(
                TurnEndReasonIndexTable.ToWire,
                TurnEndReasonIndexTable.ToDomain
            );
            yield return Case<ParkDiscreteActionKind>(
                ParkDiscreteActionKindIndexTable.ToWire,
                ParkDiscreteActionKindIndexTable.ToDomain
            );
            yield return Case<ParkMotionCommandKind>(
                ParkMotionCommandKindIndexTable.ToWire,
                ParkMotionCommandKindIndexTable.ToDomain
            );
        }

        private static TestCaseData Case<TEnum>(
            Func<TEnum, byte> toWire,
            Func<byte, TEnum> toDomain
        )
            where TEnum : struct, Enum =>
            new TestCaseData((Action)(() => AssertRoundTrip(toWire, toDomain))).SetName(
                typeof(TEnum).Name
            );

        [TestCaseSource(nameof(EveryTable))]
        public void EveryValue_HasItsOwnWireId(Action check) => check();

        [Test]
        public void NoneValues_AreWireIdZero()
        {
            Assert.That(PieceTypeIndexTable.ToWire(PieceType.None), Is.EqualTo(0));
            Assert.That(PlayerColorIndexTable.ToWire(PlayerColor.None), Is.EqualTo(0));
            Assert.That(BudgetKindIndexTable.ToWire(BudgetKind.None), Is.EqualTo(0));
            Assert.That(PieceChannelIndexTable.ToWire(PieceChannel.None), Is.EqualTo(0));
        }
    }
}
