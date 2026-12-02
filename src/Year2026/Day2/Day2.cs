using System.Runtime.CompilerServices;
using Utilities.Extensions;

namespace Year2026;

public class Day2
{
    private const string Waypoints = "roygbv";
    private static readonly int Stride = Waypoints.Length;
    private record struct Travel(int Position, int Distance);

    [Theory]
    [InlineData("obbvb", 16)]
    [InlineData("roygbv", 11)]
    [InlineData("vbgyor", 30)]
    [InlineData("vvvvvv", 35)]
    [FileData("data.txt", 3914)]
    public void Part1(string data, int result)
    {
        var distance = data
            .Aggregate(
                new Travel(0, 0),
                (t, dest) =>
                {
                    var nextOffset = Waypoints.IndexOf(dest);
                    return Travelto(t, nextOffset);
                },
                t => t.Distance
            );

        Assert.Equal(result, distance);
    }

    private static Travel Travelto(Travel t, int nextOffset)
    {
        var traveledDistance = ((nextOffset - t.Position + Stride) % Stride) switch
        {
            0 => Waypoints.Length,
            int n => n
        };
        return new(nextOffset, t.Distance + traveledDistance);
    }

    [Theory]
    [InlineData("rybryb", 32)]
    [InlineData("vrvbvg", 33)]
    [InlineData("groovyyoyo", 55)]
    [InlineData("roygbvroygbvroygbv", 103)]
    [FileData("data.txt", 6451)]
    public void Part2(string data, int result)
    {
        var budget = data
            .ToFrequencies()
            .ToDictionary(
                kvp => Waypoints.IndexOf(kvp.Key),
                kvp => kvp.Value
            );

        var travel = new Travel(0, 0);

        while (true)
        {
            var next = FindNextDestination(budget.AsReadOnly(), travel);

            if (next == -1)
            {
                break;
            }

            budget[next]--;

            travel = Travelto(travel, next);
        }

        Assert.Equal(result, travel.Distance);

        static int FindNextDestination(IReadOnlyDictionary<int, int> budget, Travel travel)
        {
            List<int[]> optimalDestinations = [
                [0, 5, 4, 3, 2, 1],
                [1, 0, 5, 4, 3, 2],
                [2, 1, 0, 5, 4, 3],
                [3, 2, 1, 0, 5, 4],
                [4, 3, 2, 1, 0, 5],
                [5, 4, 3, 2, 1, 0]
            ];

            return optimalDestinations[travel.Position]
                .FirstOrDefault(d => budget.GetValueOrDefault(d, 0) > 0, -1);
        }
    }
}
