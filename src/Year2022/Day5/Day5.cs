using System.Text.RegularExpressions;
using Utilities.Extensions;

namespace Year2022;

public partial class Day5
{
    [GeneratedRegex(@"move (\d+) from (\d+) to (\d+)")]
    private partial Regex ParseInstruction();

    [GeneratedRegex(@".*\s(\d+)")]
    private partial Regex ColumnCount();

    [Theory]
    [FileLines("data_sample.txt", "CMZ", Trim = false)]
    [FileLines("data.txt", "RNZLFZSJH", Trim = false)]
    public void Part1(IEnumerable<string> data, string result)
    {
        var initial = data
            .TakeWhile(l => string.IsNullOrWhiteSpace(l) == false)
            .ToArray();

        var instructions = data
            .Skip(initial.Length + 1)
            .Select(l => ParseInstruction().Match(l));

        var columns = ColumnCount()
            .Match(initial[^1])
            .Groups[1]
            .Value
            .ToInteger();

        var stacks = initial[..^1]
            .Reverse()
            .Aggregate(
                Enumerable.Range(0, columns)
                    .Select(i => new Stack<char>())
                    .ToArray(),
                (s, l) =>
                {
                    for (var i = 0; i <= l.Length / 4; i++)
                    {
                        var chunk = l.Substring(i * 4, 3);

                        if (chunk is ['[', char c, ']'])
                        {
                            s[i].Push(c);
                        }
                    }

                    return s;
                }
            );

        foreach (var l in instructions)
        {
            var count = l.Groups[1].Value.ToInteger();
            var from = l.Groups[2].Value.ToInteger();
            var to = l.Groups[3].Value.ToInteger();

            for (var i = 0; i < count; i++)
            {
                stacks[to - 1].Push(stacks[from - 1].Pop());
            }
        }

        var str = string.Join("", stacks.Select(s => s.Peek()));

        Assert.Equal(result, str);
    }

    [Theory]
    [FileLines("data_sample.txt", "MCD", Trim = false)]
    [FileLines("data.txt", "CNSFCGJSM", Trim = false)]
    public void Part2(IEnumerable<string> data, string result)
    {
        var initial = data
            .TakeWhile(l => string.IsNullOrWhiteSpace(l) == false)
            .ToArray();

        var instructions = data
            .Skip(initial.Length + 1)
            .Select(l => ParseInstruction().Match(l));

        var columns = ColumnCount()
            .Match(initial[^1])
            .Groups[1]
            .Value
            .ToInteger();

        var stacks = initial[..^1]
            .Reverse()
            .Aggregate(
                Enumerable.Range(0, columns)
                    .Select(i => new Stack<char>())
                    .ToArray(),
                (s, l) =>
                {
                    for (var i = 0; i <= l.Length / 4; i++)
                    {
                        var chunk = l.Substring(i * 4, 3);

                        if (chunk is ['[', char c, ']'])
                        {
                            s[i].Push(c);
                        }
                    }

                    return s;
                }
            );

        foreach (var l in instructions)
        {
            var count = l.Groups[1].Value.ToInteger();
            var from = l.Groups[2].Value.ToInteger();
            var to = l.Groups[3].Value.ToInteger();

            var items = Enumerable
                .Range(0, count)
                .Select(_ => stacks[from - 1].Pop())
                .Reverse();

            foreach (var i in items)
            {
                stacks[to - 1].Push(i);
            }
        }

        var str = string.Join("", stacks.Select(s => s.Peek()));

        Assert.Equal(result, str);
    }
}
