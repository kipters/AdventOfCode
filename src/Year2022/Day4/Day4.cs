using System.Text.RegularExpressions;
using Utilities.Extensions;

namespace Year2022;

public partial class Day4
{
    [GeneratedRegex(@"(\d+)-(\d+),(\d+)-(\d+)")]
    private partial Regex ParseLine();

    [Theory]
    [FileData("data_sample.txt", 2)]
    [FileData("data.txt", 475)]
    public void Part1(string data, int result)
    {
        var overlappingSections = ParseLine()
            .Matches(data)
            .Count(m =>
            {
                var (first, second) = m
                    .Groups
                    .Values
                    .Skip(1)
                    .Select(g => int.Parse(g.Value))
                    .ToArray()
                    .Then(s => ((s[0], s[1]), (s[2], s[3])));

                return first.FullyContains(second) || second.FullyContains(first);
            });

        Assert.Equal(overlappingSections, result);
    }

    [Theory]
    [FileData("data_sample.txt", 4)]
    [FileData("data.txt", 825)]
    public void Part2(string data, int result)
    {
        var overlappingSections = ParseLine()
            .Matches(data)
            .Count(m =>
            {
                var (first, second) = m
                    .Groups
                    .Values
                    .Skip(1)
                    .Select(g => int.Parse(g.Value))
                    .ToArray()
                    .Then(s => ((s[0], s[1]), (s[2], s[3])));

                return first.Overlaps(second);
            });

        Assert.Equal(overlappingSections, result);
    }
}
