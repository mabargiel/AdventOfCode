using System.Linq;
using NUnit.Framework;
using Shouldly;

namespace AdventOfCode.Tests._2026;

public class Day1
{
    private Days._2026.Day1 _day1;

    [SetUp]
    public void Initialize()
    {
        _day1 = new Days._2026.Day1();
    }

    [Test]
    [TestCase(
        """
            57
            57
            55
            57
            76
            78
            57
            45
            43
            78
            43
            76
            43
            78
            57
            45
            57
            76
            43
            43
            76
            """,
        186276
    )]
    public void Part1_should_get_3_most_common_ids(string testInput, int expectedResult)
    {
        var parsedInput = _day1.ParseRawInput(testInput);

        var result = _day1.Part1(parsedInput);

        result.ShouldBe(expectedResult);
    }

    [Test]
    [TestCase(
        """
            57
            57
            55
            57
            76
            78
            57
            45
            43
            78
            43
            76
            43
            78
            57
            45
            57
            76
            43
            43
            76
            """,
        193050
    )]
    public void Part2_should_get_3_least_common_ids(string testInput, int expectedResult)
    {
        var parsedInput = _day1.ParseRawInput(testInput);

        var result = _day1.Part2(parsedInput);

        result.ShouldBe(expectedResult);
    }
}
