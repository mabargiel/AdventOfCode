using System;
using System.Linq;

namespace AdventOfCode.Days._2026;

public class Day1 : AdventDay<int[], int, int>
{
    public override int[] ParseRawInput(string rawInput)
    {
        return [.. rawInput.Trim().Split(Environment.NewLine).Select(int.Parse)];
    }

    public override int Part1(int[] input)
    {
        return input
            .GroupBy(x => x)
            .OrderByDescending(x => x.Count())
            .Take(3)
            .Aggregate(1, (prev, curr) => prev * curr.Key);
    }

    public override int Part2(int[] input)
    {
        return input
            .GroupBy(x => x)
            .OrderBy(x => x.Count())
            .Take(3)
            .Aggregate(1, (prev, curr) => prev * curr.Key);
    }
}
