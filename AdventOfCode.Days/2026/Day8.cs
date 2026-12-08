using System;
using System.Linq;
using System.Text;

namespace AdventOfCode.Days._2026;

public class Day8 : AdventDay<PasswordParams, string, string>
{
    public override PasswordParams ParseRawInput(string rawInput)
    {
        var split = rawInput.Trim().Split(Environment.NewLine);
        var seed = split[0].Split(": ")[1];
        var start = int.Parse(split[1].Split(": ")[1]) - 1;
        var length = int.Parse(split[2].Split(": ")[1]);

        return new PasswordParams(seed, start, length);
    }

    public override string Part1(PasswordParams input)
    {
        var passwordStart = input.Start;
        var seedLength = input.Seed.Length;
        return FindPassword(input, passwordStart, seedLength);
    }

    public override string Part2(PasswordParams input)
    {
        var passwordStart = input.Start + 100_000_000_000_000;
        var seedLength = input.Seed.Length;
        return FindPassword(input, passwordStart, seedLength);
    }

    private static string FindPassword(PasswordParams input, long passwordStart, int seedLength)
    {
        var password = new StringBuilder();

        for (var i = 0; i < input.Length; i++)
        {
            var position = passwordStart + i;

            while (position >= seedLength)
            {
                long step = 0,
                    chunkStart = seedLength;

                while (chunkStart + step + 1 <= position)
                {
                    chunkStart += step + 1;
                    step++;
                }

                var offsetInChunk = position - chunkStart;
                position = 2 * step - offsetInChunk;
            }

            password.Append(input.Seed[(int)position]);
        }

        return password.ToString();
    }
}

public record PasswordParams(string Seed, int Start, int Length);
