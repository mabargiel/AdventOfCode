using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using AdventOfCode.Days.Common;
using MathNet.Numerics.LinearAlgebra;

namespace AdventOfCode.Days._2026;

public partial class Day7 : AdventDay<Pos[], string, string>
{
    public override Pos[] ParseRawInput(string rawInput)
    {
        return rawInput.Trim().Split(Environment.NewLine).Select(ParseClue).ToArray();
    }

    public override string Part1(Pos[] input)
    {
        return Locate(input, "SHOVEL").ToString();
    }

    public override string Part2(Pos[] input)
    {
        return Locate(input, "X").ToString();
    }

    private static Point Locate(Pos[] clues, string label)
    {
        var column = clues
            .SelectMany(c => c.Names)
            .Distinct()
            .Select((name, i) => (name, i))
            .ToDictionary(x => x.name, x => x.i);

        var a = Matrix<double>.Build.Dense(clues.Length, column.Count);
        var b = Matrix<double>.Build.Dense(clues.Length, 2);

        for (var row = 0; row < clues.Length; row++)
        {
            var clue = clues[row];

            switch (clue)
            {
                case AtPos at:
                    a[row, column[at.Name]] += 1;
                    b[row, 0] = at.Location.X;
                    b[row, 1] = at.Location.Y;
                    break;

                case OffsetPos offset:
                    a[row, column[offset.Name]] += 1;
                    a[row, column[offset.From]] -= 1;
                    b[row, 0] = offset.Offset.X;
                    b[row, 1] = offset.Offset.Y;
                    break;

                case BetweenPos between:
                    a[row, column[between.Name]] += 2;
                    a[row, column[between.A]] -= 1;
                    a[row, column[between.B]] -= 1;
                    break;
            }
        }

        var solution = a.PseudoInverse() * b;

        var i = column[label];
        return new Point((int)Math.Round(solution[i, 0]), (int)Math.Round(solution[i, 1]));
    }

    private static Pos ParseClue(string line)
    {
        if (AtRegex().Match(line) is { Success: true } at)
        {
            return new AtPos(at.Groups["name"].Value, ToPoint(at.Groups["x"], at.Groups["y"]));
        }

        if (OffsetRegex().Match(line) is { Success: true } offset)
        {
            return new OffsetPos(
                offset.Groups["name"].Value,
                offset.Groups["ref"].Value,
                ToPoint(offset.Groups["dx"], offset.Groups["dy"])
            );
        }

        if (BetweenRegex().Match(line) is { Success: true } between)
        {
            return new BetweenPos(
                between.Groups["name"].Value,
                between.Groups["a"].Value,
                between.Groups["b"].Value
            );
        }

        throw new FormatException($"Unrecognised line: {line}");
    }

    private static Point ToPoint(Group x, Group y) => new(int.Parse(x.Value), int.Parse(y.Value));

    [GeneratedRegex(@"^(?<name>\w+) is at (?<x>-?\d+),(?<y>-?\d+)$")]
    private static partial Regex AtRegex();

    [GeneratedRegex(@"^(?<name>\w+) is (?<dx>[+-]?\d+),(?<dy>[+-]?\d+) from (?<ref>\w+)$")]
    private static partial Regex OffsetRegex();

    [GeneratedRegex(@"^(?<name>\w+) is between (?<a>\w+) and (?<b>\w+)$")]
    private static partial Regex BetweenRegex();
}

public abstract record Pos(string Name)
{
    public abstract IEnumerable<string> Names { get; }
}

public record AtPos(string Name, Point Location) : Pos(Name)
{
    public override IEnumerable<string> Names => [Name];
}

public record OffsetPos(string Name, string From, Point Offset) : Pos(Name)
{
    public override IEnumerable<string> Names => [Name, From];
}

public record BetweenPos(string Name, string A, string B) : Pos(Name)
{
    public override IEnumerable<string> Names => [Name, A, B];
}
