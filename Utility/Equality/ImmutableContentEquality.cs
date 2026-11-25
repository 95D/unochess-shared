using System;
using System.Collections.Immutable;
using System.Linq;

namespace UnoChessShared.Utility.Equality
{
    /// <summary>
    /// A set of content comparisons for the immutable collections inside records, which compare by reference on their own.
    /// </summary>
    public static class ImmutableContentEquality
    {
        /// <summary>
        /// Whether both arrays hold equal items in the same order; two default arrays are equal.
        /// </summary>
        public static bool AreEqual<T>(ImmutableArray<T> a, ImmutableArray<T> b)
        {
            if (a.IsDefault || b.IsDefault)
                return a.IsDefault == b.IsDefault;
            return a.SequenceEqual(b);
        }

        /// <summary>
        /// Whether both lists hold equal items in the same order; two null lists are equal.
        /// </summary>
        public static bool AreEqual<T>(ImmutableList<T> a, ImmutableList<T> b)
        {
            if (a == null || b == null)
                return a == b;
            return a.SequenceEqual(b);
        }

        /// <summary>
        /// Whether both sets hold the same items; two null sets are equal.
        /// </summary>
        public static bool AreEqual<T>(ImmutableHashSet<T> a, ImmutableHashSet<T> b)
        {
            if (a == null || b == null)
                return a == b;
            return a.SetEquals(b);
        }

        /// <summary>
        /// Whether both dictionaries hold the same keys with equal values, whatever their order.
        /// </summary>
        public static bool AreEqual<TKey, TValue>(
            ImmutableDictionary<TKey, TValue> a,
            ImmutableDictionary<TKey, TValue> b,
            Func<TValue, TValue, bool> areValuesEqual
        )
        {
            if (a == null || b == null)
                return a == b;
            if (a.Count != b.Count)
                return false;
            return a.All(pair =>
                b.TryGetValue(pair.Key, out var other) && areValuesEqual(pair.Value, other)
            );
        }
    }
}
