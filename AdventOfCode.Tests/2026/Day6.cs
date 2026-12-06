using AdventOfCode.Days.Common;
using NUnit.Framework;
using Shouldly;

namespace AdventOfCode.Tests._2026;

public class Day6
{
    private Days._2026.Day6 _day6;

    [SetUp]
    public void Initialize()
    {
        _day6 = new Days._2026.Day6();
    }

    [Test]
    [TestCase(
        """
            7-8
            6-9,8
            1-4,6
            5-7,6,2
            9-2,4
            3-1
            8-3
            """,
        6
    )]
    [TestCase(
        """
            12-4,1,22,21
            9-19,15,10,18
            15-3,7
            24-23
            17-14,8
            5-18,11,13
            16-17,22
            7-10,24
            20-14,6
            6-23
            21-13
            19-1,25
            1-8,16
            2-22,21
            8-25,20
            10-23,25
            4-19,13,18
            25-6
            3-18,11
            """,
        19
    )]
    public void Part1_should_find_center_light(string testInput, int expectedResult)
    {
        var parsedInput = _day6.ParseRawInput(testInput);

        var result = _day6.Part1(parsedInput);

        result.ShouldBe(expectedResult);
    }

    [Test]
    [TestCase(
        """
            7-8
            6-9,8
            1-4,6
            5-7,6,2
            9-2,4
            3-1
            8-3
            """,
        "12,22"
    )]
    public void Part2_should_find_center_light_after_proper_rotation(
        string testInput,
        string expectedResult
    )
    {
        var day6 = new Days._2026.Day6
        {
            Light1Target = new Point(11, 20),
            Light2Target = new Point(10, 22),
            Light3Target = new Point(12, 20),
            AskedLight = 7,
        };
        var parsedInput = day6.ParseRawInput(testInput);

        var result = day6.Part2(parsedInput);

        result.ShouldBe(expectedResult);
    }
}
