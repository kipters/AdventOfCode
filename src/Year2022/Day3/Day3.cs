using Utilities.Extensions;

namespace Year2022;

public class Day3
{
    private const string Priorities = "_abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ";

    [Theory]
    [FileLines("data_sample.txt", 157)]
    [FileLines("data.txt", 8349)]
    public void Part1(IEnumerable<string> data, int result)
    {
        var sum = data
            .Select(l => l.Take(l.Length / 2).Intersect(l.Skip(l.Length / 2)))
            .SelectMany(c => c)
            .Sum(Priorities.IndexOf);

        Assert.Equal(result, sum);
    }

    [Theory]
    [FileLines("data_sample.txt", 70)]
    [FileLines("data.txt", 2681)]
    public void Part2(IEnumerable<string> data, int result)
    {
        var sum = data
            .Chunk(3)
            .Select(g => g[0].Intersect(g[1]).Intersect(g[2]))
            .Assert(c => c.Count() == 1)
            .SelectMany(c => c)
            .Sum(Priorities.IndexOf);

        Assert.Equal(result, sum);
    }
}
