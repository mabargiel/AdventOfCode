using NUnit.Framework;
using Shouldly;

namespace AdventOfCode.Tests._2026;

public class Day3
{
    private Days._2026.Day3 _day3;

    [SetUp]
    public void Initialize()
    {
        _day3 = new Days._2026.Day3();
    }

    [Test]
    [TestCase(
        """
            #...#
            .....
            .....
            .....
            #...#
            """,
        1
    )]
    [TestCase(
        """
            .#..#
            .....
            .....
            .#..#
            .....
            """,
        1
    )]
    [TestCase(
        """
            #.###
            .##.#
            ##.##
            .#.#.
            .##.#
            """,
        1
    )]
    [TestCase(
        """
            #..#
            .##.
            .##.
            #..#
            """,
        2
    )]
    [TestCase(
        """
            #...#..
            .......
            ..#...#
            .......
            #...#..
            .......
            ..#...#
            """,
        2
    )]
    [TestCase(
        """
            #.#.#
            .....
            #.#.#
            .....
            #.#.#
            """,
        5
    )]
    [TestCase(
        """
            #####
            #####
            #####
            #####
            #####
            """,
        30
    )]
    public void Part1_should_count_squares(string testInput, int expectedResult)
    {
        var parsedInput = _day3.ParseRawInput(testInput);

        var result = _day3.Part1(parsedInput);

        result.ShouldBe(expectedResult);
    }

    [Test]
    [TestCase(
        """
            #...#
            .....
            .....
            .....
            #...#
            """,
        1
    )]
    [TestCase(
        """
            .#...
            ....#
            .....
            #....
            ...#.
            """,
        1
    )]
    [TestCase(
        """
            ..#..
            .....
            #...#
            .....
            ..#..
            """,
        1
    )]
    [TestCase(
        """
            ....#..
            .......
            #......
            .......
            ......#
            .......
            ..#....
            """,
        1
    )]
    [TestCase(
        """
            #..#..#
            .......
            .......
            #..#..#
            .......
            .......
            #..#..#
            """,
        6
    )]
    [TestCase(
        """
            ..#....
            ....#..
            .#....#
            ...#...
            #....#.
            ..#....
            ....#..
            """,
        6
    )]
    [TestCase(
        """
            #.###
            .##.#
            ##.##
            .#.#.
            .##.#
            """,
        5
    )]
    [TestCase(
        """
            #######
            #######
            #######
            #######
            #######
            #######
            #######
            """,
        196
    )]
    public void Part2_should_count_squares_at_any_rotation(string testInput, int expectedResult)
    {
        var parsedInput = _day3.ParseRawInput(testInput);

        var result = _day3.Part2(parsedInput);

        result.ShouldBe(expectedResult);
    }
}
