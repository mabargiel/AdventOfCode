using System;
using System.Linq;

namespace AdventOfCode.Days._2026;

public class Day2 : AdventDay<char[], int, int>
{
    private const string waypointPattern = "roygbv";

    public override char[] ParseRawInput(string rawInput)
    {
        return [.. rawInput.Trim()];
    }

    public override int Part1(char[] input)
    {
        var totalDistance = 0;
        var currentPos = 0;
        foreach (var color in input)
        {
            var nextColorIndex = waypointPattern.IndexOf(color);
            totalDistance += CalculateForwardDistance(nextColorIndex, currentPos);
            currentPos = nextColorIndex;
        }

        return totalDistance;
    }

    public override int Part2(char[] input)
    {
        var totalDistance = 0;
        var currentPos = 0;

        var inputList = input.ToList();

        while (inputList.Count > 0)
        {
            var nextColorWithFarthestDist = inputList
                .Distinct()
                .Select(color =>
                    (
                        Color: color,
                        Distance: CalculateForwardDistance(
                            waypointPattern.IndexOf(color),
                            currentPos
                        )
                    )
                )
                .MaxBy(x => x.Distance);

            totalDistance += nextColorWithFarthestDist.Distance;
            currentPos = waypointPattern.IndexOf(nextColorWithFarthestDist.Color);
            inputList.Remove(nextColorWithFarthestDist.Color);
        }

        return totalDistance;
    }

    private static int CalculateForwardDistance(int nextColorIndex, int currentPos)
    {
        if (nextColorIndex > currentPos)
        {
            return nextColorIndex - currentPos;
        }

        return waypointPattern[currentPos..].Length + nextColorIndex;
    }
}
