using NUnit.Framework;
using Shouldly;

namespace AdventOfCode.Tests._2026;

public class Day4
{
    private Days._2026.Day4 _day4;

    [SetUp]
    public void Initialize()
    {
        _day4 = new Days._2026.Day4();
    }

    [Test]
    [TestCase(
        """
            rgbrgbrgbr
            ?rv
            o??v???y
            ??bg?v??
            ??b?????
            ???
            vvvvv
            ??r??
            b?
            y?o?????
            """,
        22
    )]
    [TestCase("??rggr", 3)]
    public void Part1_should_calculate_price_per_line(string testInput, int expectedResult)
    {
        var parsedInput = _day4.ParseRawInput(testInput);

        var result = _day4.Part1(parsedInput);

        result.ShouldBe(expectedResult);
    }

    [Test]
    [TestCase(
        """
            rro??
            ?g
            ?g???
            ??r?????
            ??g?
            ??
            yy?v?o
            ???v
            b?g??
            ?y??v?or
            ????r?o
            ??
            ?????
            ?r??v?r
            """,
        16
    )]
    public void Part2_should_calculate_price_for_merged_lines_into_one_barcode(
        string testInput,
        int expectedResult
    )
    {
        var parsedInput = _day4.ParseRawInput(testInput);

        var result = _day4.Part2(parsedInput);

        result.ShouldBe(expectedResult);
    }
}
