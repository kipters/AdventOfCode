using System.Text.RegularExpressions;

namespace Year2022;

public partial class Day2
{
    private enum Shape
    {
        Rock = 1,
        Paper,
        Scissors
    }

    private static Shape ParseShape(char c) => c switch
    {
        'A' or 'X' => Shape.Rock,
        'B' or 'Y' => Shape.Paper,
        'C' or 'Z' => Shape.Scissors,
        _ => throw new ArgumentOutOfRangeException(nameof(c))
    };

    private static int Score(Shape opponent, Shape player)
    {
        var score = (int) player;

        score += (opponent, player) switch
        {
            (Shape o, Shape p) when o == p => 3,

            (Shape.Rock, Shape.Paper) => 6,
            (Shape.Rock, Shape.Scissors) => 0,

            (Shape.Paper, Shape.Rock) => 0,
            (Shape.Paper, Shape.Scissors) => 6,

            (Shape.Scissors, Shape.Rock) => 6,
            (Shape.Scissors, Shape.Paper) => 0,

            _ => throw new NotImplementedException()
        };

        return score;
    }

    [GeneratedRegex(@"([ABC])\s([XYZ])", RegexOptions.Singleline)]
    private partial Regex ParseTurn();

    [Theory]
    [FileData("data_sample.txt", 15)]
    [FileData("data.txt", 9241)]
    public void Part1(string data, int result)
    {
        var score = ParseTurn()
            .Matches(data)
            .Select(m => (
                opponent: ParseShape(m.Groups[1].Value[0]),
                player: ParseShape(m.Groups[2].Value[0])
            ))
            .Sum(t => Score(t.opponent, t.player));

        Assert.Equal(result, score);
    }

    [Theory]
    [FileData("data_sample.txt", 12)]
    [FileData("data.txt", 14610)]
    public void Part2(string data, int result)
    {
        var score = ParseTurn()
            .Matches(data)
            .Select(m =>
            {
                var opponent = ParseShape(m.Groups[1].Value[0]);
                var outcome = m.Groups[2].Value[0];

                var player = (opponent, outcome) switch
                {
                    (Shape s, 'Y') => s,

                    (Shape.Rock, 'X') => Shape.Scissors,
                    (Shape.Rock, 'Z') => Shape.Paper,

                    (Shape.Paper, 'X') => Shape.Rock,
                    (Shape.Paper, 'Z') => Shape.Scissors,

                    (Shape.Scissors, 'X') => Shape.Paper,
                    (Shape.Scissors, 'Z') => Shape.Rock,

                    _ => throw new ArgumentOutOfRangeException(nameof(m))
                };

                return (opponent, player);
            })
            .Sum(t => Score(t.opponent, t.player));

        Assert.Equal(result, score);
    }
}
