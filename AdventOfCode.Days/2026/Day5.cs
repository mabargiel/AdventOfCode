using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using Combinatorics.Collections;

namespace AdventOfCode.Days._2026;

public partial class Day5 : AdventDay<string[], int, int>
{
    public override string[] ParseRawInput(string rawInput)
    {
        return rawInput.Trim().Split(' ');
    }

    public override int Part1(string[] input)
    {
        var numbers = new HashSet<int>();

        var variations2 = new Variations<string>(input, 2, GenerateOption.WithRepetition).ToArray();
        var variations3 = new Variations<string>(input, 3, GenerateOption.WithRepetition).ToArray();
        var allVariations = variations2
            .Concat(variations3)
            .Concat(input.Select(i => new[] { i }))
            .ToArray();

        foreach (var buttons in allVariations)
        {
            var number = 0;

            foreach (var button in buttons)
            {
                number = PressButton(button, number);
            }

            numbers.Add(number);
        }

        return numbers.Sum();
    }

    public override int Part2(string[] input)
    {
        var numbers = new HashSet<int>();

        FindNumbers(input, numbers, 0);

        return numbers.Sum();
    }

    private static void FindNumbers(string[] input, HashSet<int> numbers, int number)
    {
        foreach (var button in input)
        {
            var newNumber = PressButton(button, number);

            if (newNumber.ToString().Length > 4)
            {
                continue;
            }

            if (numbers.Add(newNumber))
            {
                FindNumbers(input, numbers, newNumber);
            }
        }
    }

    private static int PressButton(string button, int number)
    {
        var matchAppend = AppendButton().Match(button);

        if (matchAppend.Success)
        {
            number =
                number == 0
                    ? int.Parse(matchAppend.Groups[1].Value)
                    : int.Parse(number + matchAppend.Groups[1].Value);

            return number;
        }

        var matchMultiply = MultiplyButton().Match(button);

        if (matchMultiply.Success)
        {
            number *= int.Parse(matchMultiply.Groups[1].Value);
            return number;
        }

        var matchDivide = DivideButton().Match(button);

        if (matchDivide.Success)
        {
            number /= int.Parse(matchDivide.Groups[1].Value);
            return number;
        }

        var matchReplace = ReplaceButton().Match(button);

        if (matchReplace.Success)
        {
            var s = number.ToString();
            s = s.Replace(matchReplace.Groups[1].Value, matchReplace.Groups[2].Value);
            number = int.Parse(s);
        }

        if (button == "[oct]")
        {
            number = ToOctal(number);
            return number;
        }

        if (button == "[bksp]")
        {
            var s = number.ToString();
            if (s.Length <= 1)
            {
                number = 0;
            }
            else
            {
                var newNumber = number.ToString()[..^1];
                number = int.Parse(newNumber);
            }
        }

        return number;
    }

    private static int ToOctal(int n)
    {
        int result = 0,
            place = 1;
        while (n > 0)
        {
            result += (n % 8) * place;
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
