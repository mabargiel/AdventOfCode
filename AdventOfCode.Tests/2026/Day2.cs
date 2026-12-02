using NUnit.Framework;
using Shouldly;

namespace AdventOfCode.Tests._2026;

public class Day2
{
    private Days._2026.Day2 _day2;

    [SetUp]
    public void Initialize()
    {
        _day2 = new Days._2026.Day2();
    }

    [Test]
    [TestCase("obbvb", 16)]
    public void Part1_should_travel_programmed_distance(string testInput, int expectedResult)
    {
        var parsedInput = _day2.ParseRawInput(testInput);

        var result = _day2.Part1(parsedInput);

        result.ShouldBe(expectedResult);
    }

    [Test]
    [TestCase("rybryb", 32)]
    [TestCase("rvvvbg", 33)]
    [TestCase("groovyyoyo", 55)]
    [TestCase("roygbvroygbvroygbv", 103)]
    public void Part2_should_rearrange_program_so_it_travels_the_furthest(
        string testInput,
        int expectedResult
    )
    {
        var parsedInput = _day2.ParseRawInput(testInput);

        var result = _day2.Part2(parsedInput);

        result.ShouldBe(expectedResult);
    }
}
