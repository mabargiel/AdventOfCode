using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Combinatorics.Collections;

namespace AdventOfCode.Days._2026;

public partial class Day5 : AdventDay<string[], int, int>
{
    private const int MaxDisplayValue = 9999;

    public override string[] ParseRawInput(string rawInput)
    {
        return rawInput.Trim().Split(' ');
    }

    public override int Part1(string[] input)
    {
        return Enumerable
            .Range(1, 3)
            .SelectMany(k => new Variations<string>(input, k, GenerateOption.WithRepetition))
            .Select(buttons => buttons.Aggregate(0, (number, button) => PressButton(button, number)))
            .ToHashSet()
            .Sum();
    }

    public override int Part2(string[] input)
    {
        var numbers = new HashSet<int>();

        FindNumbers(input, numbers, 0);

        return numbers.Sum();
    }

    private static void FindNumbers(string[] buttons, HashSet<int> numbers, int number)
    {
        foreach (var button in buttons)
        {
            var newNumber = PressButton(button, number);

            if (newNumber <= MaxDisplayValue && numbers.Add(newNumber))
            {
                FindNumbers(buttons, numbers, newNumber);
            }
        }
    }

    private static int PressButton(string button, int number)
    {
        if (button == "[oct]")
        {
            return ToOctal(number);
        }

        if (button == "[bksp]")
        {
            return number / 10;
        }

        if (AppendButton().Match(button) is { Success: true } append)
        {
            return number * 10 + Digit(append, 1);
        }

        if (MultiplyButton().Match(button) is { Success: true } multiply)
        {
            return number * Digit(multiply, 1);
        }

        if (DivideButton().Match(button) is { Success: true } divide)
        {
            return number / Digit(divide, 1);
        }

        if (ReplaceButton().Match(button) is { Success: true } replace)
        {
            var replaced = number.ToString().Replace(replace.Groups[1].Value, replace.Groups[2].Value);
            return int.Parse(replaced);
        }

        return number;
    }

    private static int Digit(Match match, int group) => int.Parse(match.Groups[group].Value);

    private static int ToOctal(int n)
    {
        int result = 0,
            place = 1;
        while (n > 0)
        {
            result += n % 8 * place;
            n /= 8;
            place *= 10;
        }
        return result;
    }

    [GeneratedRegex(@"\[(\d)\]")]
    private static partial Regex AppendButton();

    [GeneratedRegex(@"\[\*(\d)\]")]
    private static partial Regex MultiplyButton();

    [GeneratedRegex(@"\[\/(\d)\]")]
    private static partial Regex DivideButton();

    [GeneratedRegex(@"\[(\d)\-\>(\d)\]")]
    private static partial Regex ReplaceButton();
}
