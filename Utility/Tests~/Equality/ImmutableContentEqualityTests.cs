using System.Collections.Immutable;
using NUnit.Framework;
using UnoChessShared.Utility.Equality;
using UnoChessShared.Utility.Tests.Support;

namespace UnoChessShared.Utility.Tests.Equality
{
    /// <summary>
    /// A unit test for <see cref="ImmutableContentEquality"/>.
    /// </summary>
    [TestFixture]
    [Category(TestCategory.Success)]
    public sealed class ImmutableContentEqualityTests
    {
        private static bool AreValuesEqual(int a, int b) => a == b;

        [Test]
        public void Array_SameItemsInOrder_IsEqual()
        {
            Assert.That(
                ImmutableContentEquality.AreEqual(
                    ImmutableArray.Create(1, 2, 3),
                    ImmutableArray.Create(1, 2, 3)
                ),
                Is.True
            );
        }

        [Test]
        public void Array_OtherOrder_IsNotEqual()
        {
            Assert.That(
                ImmutableContentEquality.AreEqual(
                    ImmutableArray.Create(1, 2, 3),
                    ImmutableArray.Create(3, 2, 1)
                ),
                Is.False
            );
        }

        [Test]
        public void Array_Default_EqualsOnlyDefault()
        {
            Assert.That(
                ImmutableContentEquality.AreEqual(default(ImmutableArray<int>), default),
                Is.True
            );
            Assert.That(
                ImmutableContentEquality.AreEqual(default, ImmutableArray<int>.Empty),
                Is.False
            );
        }

        [Test]
        public void List_SameItemsInOrder_IsEqual()
        {
            Assert.That(
                ImmutableContentEquality.AreEqual(
                    ImmutableList.Create(1, 2, 3),
                    ImmutableList.Create(1, 2, 3)
                ),
                Is.True
            );
        }

        [Test]
        public void List_OtherOrder_IsNotEqual()
        {
            Assert.That(
                ImmutableContentEquality.AreEqual(
                    ImmutableList.Create(1, 2, 3),
                    ImmutableList.Create(3, 2, 1)
                ),
                Is.False
            );
        }

        [Test]
        public void List_Null_EqualsOnlyNull()
        {
            Assert.That(ImmutableContentEquality.AreEqual((ImmutableList<int>)null, null), Is.True);
            Assert.That(
                ImmutableContentEquality.AreEqual(null, ImmutableList<int>.Empty),
                Is.False
            );
        }

        [Test]
        public void Set_SameItemsInAnyOrder_IsEqual()
        {
            Assert.That(
                ImmutableContentEquality.AreEqual(
                    ImmutableHashSet.Create(1, 2, 3),
                    ImmutableHashSet.Create(3, 2, 1)
                ),
                Is.True
            );
        }

        [Test]
        public void Set_OtherItems_IsNotEqual()
        {
            Assert.That(
                ImmutableContentEquality.AreEqual(
                    ImmutableHashSet.Create(1, 2, 3),
                    ImmutableHashSet.Create(1, 2)
                ),
                Is.False
            );
        }

        [Test]
        public void Set_Null_EqualsOnlyNull()
        {
            Assert.That(
                ImmutableContentEquality.AreEqual((ImmutableHashSet<int>)null, null),
                Is.True
            );
            Assert.That(
                ImmutableContentEquality.AreEqual(null, ImmutableHashSet<int>.Empty),
                Is.False
            );
        }

        [Test]
        public void Dictionary_SamePairsInAnyOrder_IsEqual()
        {
            var a = ImmutableDictionary<string, int>.Empty.Add("a", 1).Add("b", 2);
            var b = ImmutableDictionary<string, int>.Empty.Add("b", 2).Add("a", 1);

            Assert.That(ImmutableContentEquality.AreEqual(a, b, AreValuesEqual), Is.True);
        }

        [Test]
        public void Dictionary_OtherValueOrKey_IsNotEqual()
        {
            var a = ImmutableDictionary<string, int>.Empty.Add("a", 1);

            Assert.That(
                ImmutableContentEquality.AreEqual(
                    a,
                    ImmutableDictionary<string, int>.Empty.Add("a", 2),
                    AreValuesEqual
                ),
                Is.False
            );
            Assert.That(
                ImmutableContentEquality.AreEqual(
                    a,
                    ImmutableDictionary<string, int>.Empty.Add("b", 1),
                    AreValuesEqual
                ),
                Is.False
            );
        }

        [Test]
        public void Dictionary_Null_EqualsOnlyNull()
        {
            Assert.That(
                ImmutableContentEquality.AreEqual(
                    (ImmutableDictionary<string, int>)null,
                    null,
                    AreValuesEqual
                ),
                Is.True
            );
            Assert.That(
                ImmutableContentEquality.AreEqual(
                    null,
                    ImmutableDictionary<string, int>.Empty,
                    AreValuesEqual
                ),
                Is.False
            );
        }
    }
}
