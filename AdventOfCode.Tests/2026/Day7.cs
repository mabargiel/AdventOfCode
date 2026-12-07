using NUnit.Framework;
using Shouldly;

namespace AdventOfCode.Tests._2026;

public class Day7
{
    private Days._2026.Day7 _day7;

    [SetUp]
    public void Initialize()
    {
        _day7 = new Days._2026.Day7();
    }

    [Test]
    [TestCase(
        """
            A is at 10606,13707
            B is +17,-161 from A
            C is -91,+60 from D
            E is at 10379,13888
            G is +0,-0 from H
            SHOVEL is between F and C
            F is at 9960,13817
            D is between E and B
            """,
        "10185,13797"
    )]
    public void Part1_should_resolve_shovel_position(string testInput, string expectedResult)
    {
        var parsedInput = _day7.ParseRawInput(testInput);

        var result = _day7.Part1(parsedInput);

        result.ShouldBe(expectedResult);
    }

    [Test]
    [TestCase(
        """
            A is at 10606,13707
            B is +17,-161 from A
            C is -91,+60 from D
            E is at 10379,13888
            G is +0,-0 from H
            X is between F and C
            F is at 9960,13817
            D is between E and B
            """,
        "10185,13797"
    )]
    [TestCase(
        """
            WS is at 200,50
            HN is +10,-20 from WS
            W is +4,+6 from T
            DJ is between W and K
            HN is between T and CM
            CM is -4,-6 from K
            X is +1,+1 from DJ
            """,
        "215,37"
    )]
    public void Part2_should_resolve_X_position(string testInput, string expectedResult)
    {
        var parsedInput = _day7.ParseRawInput(testInput);

        var result = _day7.Part2(parsedInput);

        result.ShouldBe(expectedResult);
    }
}
