using System.Numerics;

namespace Utilities.Extensions;

public static class SetExtensions
{
    public static bool FullyContains<T>(this (T start, T end) self, (T start, T end) other)
        where T : IComparisonOperators<T, T, bool> =>
        (other.start >= self.start) && (other.end <= self.end);

    public static bool Overlaps<T>(this (T start, T end) self, (T start, T end) other)
        where T : IComparisonOperators<T, T, bool> =>
            (self.start >= other.start && self.start <= other.end) ||
            (other.start >= self.start && other.start <= self.end);
}
