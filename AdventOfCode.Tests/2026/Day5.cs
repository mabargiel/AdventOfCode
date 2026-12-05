using NUnit.Framework;
using Shouldly;

namespace AdventOfCode.Tests._2026;

public class Day5
{
    private Days._2026.Day5 _day5;

    [SetUp]
    public void Initialize()
    {
        _day5 = new Days._2026.Day5();
    }

    [Test]
    [TestCase("[9] [*9] [/2] [1->9] [oct] [bksp]", 4268)]
    public void Part1_should_sum_all_numbers_of_at_most_3_buttons(
        string testInput,
        int expectedResult
    )
    {
        var parsedInput = _day5.ParseRawInput(testInput);

        var result = _day5.Part1(parsedInput);

        result.ShouldBe(expectedResult);
    }

    [Test]
    [TestCase("[9] [*9] [/2] [1->9] [oct] [bksp]", 35332647)]
    public void Part2_should_sum_all_numbers_of_all_possible_button_variations(
        string testInput,
        int expectedResult
    )
    {
        var parsedInput = _day5.ParseRawInput(testInput);

        var result = _day5.Part2(parsedInput);

        result.ShouldBe(expectedResult);
    }
}
