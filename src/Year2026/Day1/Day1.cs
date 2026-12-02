using Utilities.Extensions;
using Xunit.Abstractions;

namespace Year2026;

public class Day1
{
    [Theory]
    [FileLines("data_sample.txt", 186276)]
    [FileLines("data.txt", 138371296)]
    public void Part1(IEnumerable<string> data, int result)
    {
        var product = data
            .Select(int.Parse)
            .ToFrequencies()
            .OrderByDescending(f => f.Value)
            .Take(3)
            .Select(t => t.Key)
            .Product();

        Assert.Equal(result, product);
    }

    [Theory]
    [FileLines("data_sample.txt", 193050)]
    [FileLines("data.txt", 445611491)]
    public void Part2(IEnumerable<string> data, int result)
    {
        var product = data
            .Select(int.Parse)
            .ToFrequencies()
            .OrderBy(f => f.Value)
            .Take(3)
            .Select(t => t.Key)
            .Product();

        Assert.Equal(result, product);
    }
}
