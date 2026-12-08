using NUnit.Framework;
using Shouldly;

namespace AdventOfCode.Tests._2026;

public class Day8
{
    private Days._2026.Day8 _day8;

    [SetUp]
    public void Initialize()
    {
        _day8 = new Days._2026.Day8();
    }

    [Test]
    [TestCase(
        """
            Seed: abcde
            Password start: 60
            Password length: 8
            """,
        "dceacbed"
    )]
    public void Part1_should_find_password(string testInput, string expectedResult)
    {
        var parsedInput = _day8.ParseRawInput(testInput);

        var result = _day8.Part1(parsedInput);

        result.ShouldBe(expectedResult);
    }

    [Test]
    [TestCase(
        """
            Seed: abcde
            Password start: 60
            Password length: 8
            """,
        "edebcaac"
    )]
    public void Part2_should_find_password_that_starts_100000000000000_later(
        string testInput,
        string expectedResult
    )
    {
        var parsedInput = _day8.ParseRawInput(testInput);

        var result = _day8.Part2(parsedInput);

        result.ShouldBe(expectedResult);
    }
}
