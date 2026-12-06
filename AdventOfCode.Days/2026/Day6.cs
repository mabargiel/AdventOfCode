using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using AdventOfCode.Days.Common;

namespace AdventOfCode.Days._2026;

public partial class Day6 : AdventDay<Graph<int>, int, string>
{
    public Point Light1Target { get; init; } = new(47, 30);
    public Point Light2Target { get; init; } = new(29, 59);
    public Point Light3Target { get; init; } = new(56, 35);
    public int AskedLight { get; init; } = 2026;

    public override Graph<int> ParseRawInput(string rawInput)
    {
        var graph = new Graph<int>();
        var adjacencyLines = rawInput.Trim().Split(Environment.NewLine);
        foreach (var adjacencyLine in adjacencyLines)
        {
            var match = AdjacencyRegex().Match(adjacencyLine);
            var leftNode = match.Groups[1].Value;
            var rightNodes = match.Groups[2].Value.Split(',');

            foreach (var rightNode in rightNodes)
            {
                graph.AddEdge(int.Parse(leftNode), int.Parse(rightNode));
                //undirected
                graph.AddEdge(int.Parse(rightNode), int.Parse(leftNode));
            }
        }

        return graph;
    }

    public override int Part1(Graph<int> input)
    {
        var corners = input.Nodes.Where(x => x.Value.Count == 2);
        var insideNodes = input.Nodes.Where(x => x.Value.Count == 4);

        foreach (var insideNode in insideNodes)
        {
            var distance = 0;
            foreach (var corner in corners)
            {
                var prevDistance = distance;
                distance = input.DijkstraShortestPath(insideNode.Key, corner.Key);

                if (prevDistance > 0 && prevDistance != distance)
                {
                    goto NextPotentialCenter;
                }
            }

            return insideNode.Key;

            NextPotentialCenter:
            ;
        }

        return -1;
    }

    public override string Part2(Graph<int> input)
    {
        var grid = GraphToGrid(input);
        var posOf = grid.ToDictionary(kv => kv.Value, kv => kv.Key);

        var p1 = posOf[1];

        foreach (var orientation in orientations)
        {
            if (Place(posOf[2]) == Light2Target && Place(posOf[3]) == Light3Target)
            {
                var answer = Place(posOf[AskedLight]);
                return $"{answer.X},{answer.Y}";
            }

            continue;

            Point Place(Point p)
            {
                var (dx, dy) = orientation(p.X - p1.X, p.Y - p1.Y);
                return new Point(Light1Target.X + dx, Light1Target.Y + dy);
            }
        }

        return "ERROR";
    }

    private static Dictionary<Point, int> GraphToGrid(Graph<int> input)
    {
        var grid = new Dictionary<Point, int>();
        var corners = input.Nodes.Where(x => x.Value.Count == 2);
        var chosenTopLeft = corners.First();

        var cornerDistances = corners
            .Select(x =>
                (
                    chosenTopLeft.Key,
                    Corner: x.Key,
                    Distance: input.DijkstraShortestPath(chosenTopLeft.Key, x.Key)
                )
            )
            .OrderBy(x => x.Distance)
            .ToArray();

        var topLeft = new Point(0, 0);
        var topRight = new Point(0, cornerDistances[1].Distance);
        var bottomLeft = new Point(cornerDistances[1].Distance, 0);
        var bottomRight = new Point(cornerDistances[1].Distance, cornerDistances[1].Distance);

        grid.Add(topRight, cornerDistances[1].Corner);
        grid.Add(topLeft, corners.First().Key);
        grid.Add(bottomLeft, cornerDistances[2].Corner);
        grid.Add(bottomRight, cornerDistances[3].Corner);

        var topEdgeNodes = input.GetShortestPath(grid[topLeft], grid[topRight]);
        var leftEdgeNodes = input.GetShortestPath(grid[topLeft], grid[bottomLeft]);

        for (var i = 1; i < cornerDistances[1].Distance; i++)
        {
            grid.Add(new Point(0, i), topEdgeNodes[i]);
        }

        for (var i = 1; i < cornerDistances[1].Distance; i++)
        {
            grid.Add(new Point(i, 0), leftEdgeNodes[i]);
        }

        for (var i = 1; i <= cornerDistances[1].Distance; i++)
        {
            for (var j = 1; j <= cornerDistances[1].Distance; j++)
            {
                if (grid.ContainsKey(new Point(i, j)))
                {
                    continue;
                }

                var above = grid[new Point(i - 1, j)];
                var left = grid[new Point(i, j - 1)];

                var connections = input
                    .Nodes.Where(x => x.Value.Contains((above, 1)) && x.Value.Contains((left, 1)))
                    .ToArray();

                grid.Add(new Point(i, j), connections.First(x => !grid.ContainsValue(x.Key)).Key);
            }
        }

        return grid;
    }

    Func<int, int, (int, int)>[] orientations =
    [
        (x, y) => (x, y), // as is
        (x, y) => (y, -x), // rotate 90°
        (x, y) => (-x, -y), // rotate 180°
        (x, y) => (-y, x), // rotate 270°
        (x, y) => (-x, y), // flip
        (x, y) => (y, x), // flip + rotate 90°
        (x, y) => (x, -y), // flip + rotate 180°
        (x, y) => (-y, -x), // flip + rotate 270°
    ];

    [GeneratedRegex(@"(\d+)-(\d+(,(\d+))*)")]
    private static partial Regex AdjacencyRegex();
}
