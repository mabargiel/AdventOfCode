using System;
using System.Collections.Generic;
using System.Linq;
using AdventOfCode.Days.Common;

namespace AdventOfCode.Days._2026;

public class Day3 : AdventDay<bool[,], int, int>
{
    public override bool[,] ParseRawInput(string rawInput)
    {
        var rows = rawInput.Trim().Split(Environment.NewLine);
        var input = new bool[rows.Length, rows[0].Length];
        for (var i = 0; i < rows.Length; i++)
        {
            for (var j = 0; j < rows[i].Length; j++)
            {
                input[i, j] = rows[i][j] == '#';
            }
        }

        return input;
    }

    public override int Part1(bool[,] input)
    {
        var rows = input.GetLength(0);
        var cols = input.GetLength(1);
        var squares = 0;

        for (var i = 0; i < rows; i++)
        {
            for (var j = 0; j < cols - 1; j++)
            {
                if (!input[i, j])
                {
                    continue;
                }

                for (var k = j + 1; k < cols; k++)
                {
                    if (!input[i, k])
                    {
                        continue;
                    }

                    var squareWallSize = k - j;

                    if (i + squareWallSize >= rows)
                    {
                        break;
                    }

                    if (
                        input[i + squareWallSize, j]
                        && input[i + squareWallSize, j + squareWallSize]
                    )
                    {
                        squares++;
                    }
                }
            }
        }

        return squares;
    }

    public override int Part2(bool[,] input)
    {
        var rows = input.GetLength(0);
        var cols = input.GetLength(1);
        var squares = 0;

        //flatten input
        var flatPointList = new List<PointF>();
        for (var i = 0; i < rows; i++)
        {
            for (var j = 0; j < cols; j++)
            {
                if (input[i, j])
                {
                    flatPointList.Add(new PointF(i, j));
                }
            }
        }

        //find squares
        var lookup = flatPointList.ToHashSet();
        for (var i = 0; i < flatPointList.Count; i++)
        {
            for (var j = i + 1; j < flatPointList.Count; j++)
            {
                var p1 = flatPointList[i];
                var p2 = flatPointList[j];
                var midPoint = new PointF((p2.X + p1.X) / 2f, (p2.Y + p1.Y) / 2f);
                var v = new PointF(midPoint.X - p1.X, midPoint.Y - p1.Y);
                var v1 = new PointF(-v.Y, v.X);
                var v2 = new PointF(v.Y, -v.X);
                var potentialCorners = new[]
                {
                    new PointF(midPoint.X + v1.X, midPoint.Y + v1.Y),
                    new PointF(midPoint.X + v2.X, midPoint.Y + v2.Y),
                };

                if (lookup.Contains(potentialCorners[0]) && lookup.Contains(potentialCorners[1]))
                {
                    squares++;
                }
            }
        }

        // is duplicated
        return squares / 2;
    }
}
