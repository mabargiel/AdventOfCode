using NUnit.Framework;
using Shouldly;

namespace AdventOfCode.Tests._2026;

public class Day10
{
    private Days._2026.Day10 _day10;

    [SetUp]
    public void Initialize()
    {
        _day10 = new Days._2026.Day10();
    }

    [Test]
    [TestCase(
        """
            ###################
            #@#...#@....#@....#
            #.#.#.#.###.#.#####
            #...#.#.#.#.#.#...#
            #.#####.#.#.#.#.#.#
            #....S#...#S#...#S#
            ###################

            #########################
            #@..#.#@....#@..#.#@....#
            #.###.#.#####.#.#.#####.#
            #.....#.#...#.#.#.#.#...#
            #####.#.#.###.###.#.#.###
            #....S#....S#....S#....S#
            #########################

            #########################
            #@..#...#@....#.#@......#
            #.#.#.#.#.#####.#.#.#####
            #.#...#.#.#.....#.#.....#
            #.#######.#.###.#.#####.#
            #...#...#.#...#.#.#...#.#
            #.#.#.###.###.#.#.###.#.#
            #.#....S#.....#S#...#..S#
            #########################
            """,
        48384
    )]
    public void Part1_should_calculate_sum_of_shortest_paths_from_robots_to_shelters(
        string testInput,
        int expectedResult
    )
    {
        var parsedInput = _day10.ParseRawInput(testInput);

        var result = _day10.Part1(parsedInput);

        result.ShouldBe(expectedResult);
    }

    [Test]
    [TestCase(
        """
            ###################
            #@#...#@....#@....#
            #.#.#.#.###.#.#####
            #...#.#.#.#.#.#...#
            #.#####.#.#.#.#.#.#
            #....S#...#S#...#S#
            ###################

            #########################
            #@..#.#@....#@..#.#@....#
            #.###.#.#####.#.#.#####.#
            #.....#.#...#.#.#.#.#...#
            #####.#.#.###.###.#.#.###
            #....S#....S#....S#....S#
            #########################

            #########################
            #@..#...#@....#.#@......#
            #.#.#.#.#.#####.#.#.#####
            #.#...#.#.#.....#.#.....#
            #.#######.#.###.#.#####.#
            #...#...#.#...#.#.#...#.#
            #.#.#.###.###.#.#.###.#.#
            #.#....S#.....#S#...#..S#
            #########################
            """,
        21 * 16 * 34
    )]
    public void Part2_should_calculate_fewest_broadcast_instructions(
        string testInput,
        int expectedResult
    )
    {
        var parsedInput = _day10.ParseRawInput(testInput);

        var result = _day10.Part2(parsedInput);

        result.ShouldBe(expectedResult);
    }
}
