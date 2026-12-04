using System;
using System.Linq;

namespace AdventOfCode.Days._2026;

public class Day4 : AdventDay<string[], int, int>
{
    public override string[] ParseRawInput(string rawInput)
    {
        return rawInput.Trim().Split(Environment.NewLine);
    }

    public override int Part1(string[] input)
    {
        return input.Sum(CalculatePrintPrice);
    }

    public override int Part2(string[] input)
    {
        var trueInput = string.Join("", input);
        return CalculatePrintPrice(trueInput);
    }

    private int CalculatePrintPrice(string line)
    {
        var price = 0;
        var barcodeLength = line.Length;
        var minPotentialPrice = line.Except("?").Distinct().Count();

        if (minPotentialPrice == 0)
        {
            price++;
            return price;
        }

        for (var min = minPotentialPrice; min <= barcodeLength; min++)
        {
            var t = line.Take(min).ToArray();

            for (var i = min; i < barcodeLength; i++)
            {
                if (line[i] == '?')
                {
                    continue;
                }

                // first potential color of next batch
                var j = i % min;
                if (t[j] == '?')
                {
                    t[j] = line[i];
                }
                else if (t[j] != line[i])
                {
                    goto nextM;
                }
            }

            price += min;
            goto nextLine;

            nextM:
            ;
        }

        nextLine:
        ;
        return price;
    }
}
