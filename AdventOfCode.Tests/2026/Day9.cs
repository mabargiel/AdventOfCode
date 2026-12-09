using System.Linq;
using NUnit.Framework;
using Shouldly;

namespace AdventOfCode.Tests._2026;

public class Day9
{
    private Days._2026.Day9 _day9;

    [SetUp]
    public void Initialize()
    {
        _day9 = new Days._2026.Day9();
    }

    [Test]
    [TestCase(
        """
            ...#..
            ......
            F...F.
            L..7..
            ......
            ...#..
            """,
        290521
    )]
    public void Part1_should_figure_shapes_and_calculate_print_time(
        string testInput,
        int expectedResult
    )
    {
        var parsedInput = _day9.ParseRawInput(testInput);

        var result = _day9.Part1(parsedInput);

        result.ShouldBe(expectedResult);
    }

    [Test]
    [TestCase(
        """
            ...#..
            ......
            F...F.
            L..7..
            ......
            ...#..
            """,
        662985
    )]
    [TestCase(
        """
            F7F-7F7F-7
            |||FJ||L7|
            ||||FJL-J|
            |LJLJF---J
            L--7#L---7
            F--JF-7F7|
            |F7#L7||||
            |||F7|LJLJ
            |||||L---7
            LJLJL----J
            """,
        2663193
    )]
    public void Part2_should_repair_board_into_single_loop(string testInput, long expectedResult)
    {
        var parsedInput = _day9.ParseRawInput(testInput);

        var result = _day9.Part2(parsedInput);

        result.ShouldBe(expectedResult);
    }
}
