using System;
using System.Collections.Generic;
using System.Linq;
using AdventOfCode.Days.Common;

namespace AdventOfCode.Days._2026;

public enum GridItem
{
    OpenPath,
    Robot,
    TimeStone,
    Shelter,
}

public class Day10 : AdventDay<GridItem[][,], long, long>
{
    public override GridItem[][,] ParseRawInput(string rawInput)
    {
        var rawGrids = rawInput.Trim().Split(Environment.NewLine + Environment.NewLine);
        var grids = new List<GridItem[,]>();

        foreach (var rawGrid in rawGrids)
        {
            var rows = rawGrid.Split(Environment.NewLine);
            var rowsLength = rows.Length;
            var colsLength = rows[0].Length;
            var grid = new GridItem[rowsLength, colsLength];

            for (var i = 0; i < rowsLength; i++)
            {
                for (var j = 0; j < colsLength; j++)
                {
                    grid[i, j] = rows[i][j] switch
                    {
                        '#' => GridItem.TimeStone,
                        '.' => GridItem.OpenPath,
                        'S' => GridItem.Shelter,
                        '@' => GridItem.Robot,
                        _ => throw new ArgumentException($"Unknown grid item {rows[i][j]}"),
                    };
                }
            }

            grids.Add(grid);
        }

        return [.. grids];
    }

    public override long Part1(GridItem[][,] input)
    {
        long result = 1;

        foreach (var grid in input)
        {
            var robots = grid.Where(x => x == GridItem.Robot).ToArray();
            var shelters = grid.Where(x => x == GridItem.Shelter).ToArray();

            var graph = BuildGraph(grid);

            var stepsToShelter = robots
                .Select(robot =>
                    shelters.Select(shelter => graph.DijkstraShortestPath(robot, shelter)).ToArray()
                )
                .ToArray();

            result *= FewestTotalSteps(stepsToShelter, shelters.Length);
        }

        return result;
    }

    private static Graph<(int Y, int X)> BuildGraph(GridItem[,] grid)
    {
        var graph = new Graph<(int Y, int X)>();
        var walkable = grid.Where(x => x != GridItem.TimeStone).ToHashSet();

        foreach (var tile in walkable)
        {
            foreach (var (dy, dx) in Moves)
            {
                var neighbour = (Y: tile.Y + dy, X: tile.X + dx);

                if (walkable.Contains(neighbour))
                {
                    graph.AddEdge(tile, neighbour);
                }
            }
        }

        return graph;
    }

    private static int FewestTotalSteps(int[][] stepsToShelter, int sheltersCount)
    {
        var usedShelters = new bool[sheltersCount];

        return TryRobot(0);

        int TryRobot(int robot)
        {
            if (robot == stepsToShelter.Length)
            {
                return 0;
            }

            var fewest = int.MaxValue;

            for (var shelter = 0; shelter < sheltersCount; shelter++)
            {
                var steps = stepsToShelter[robot][shelter];

                if (usedShelters[shelter] || steps == int.MaxValue)
                {
                    continue;
                }

                usedShelters[shelter] = true;
                var stepsForOtherRobots = TryRobot(robot + 1);
                usedShelters[shelter] = false;

                if (stepsForOtherRobots != int.MaxValue)
                {
                    fewest = Math.Min(fewest, steps + stepsForOtherRobots);
                }
            }

            return fewest;
        }
    }

    private static readonly (int Dy, int Dx)[] Moves = [(-1, 0), (1, 0), (0, -1), (0, 1)];

    public override long Part2(GridItem[][,] input)
    {
        return input.Aggregate<GridItem[,]?, long>(
            1,
            (current, grid) => current * FewestBroadcastInstructions(grid)
        );
    }

    private static int FewestBroadcastInstructions(GridItem[,] grid)
    {
        var startPositions = grid.Where(x => x == GridItem.Robot).ToArray();
        var stepsToShelter = StepsToNearestShelter(grid);

        var fewestInstructions = new Dictionary<string, int> { [Key(startPositions)] = 0 };
        var queue = new PriorityQueue<((int Y, int X)[] Positions, int Instructions), int>();
        queue.Enqueue((startPositions, 0), Estimate(startPositions));

        while (queue.Count > 0)
        {
            var (positions, instructions) = queue.Dequeue();

            if (AllInShelters(grid, positions))
            {
                return instructions;
            }

            foreach (var move in Moves)
            {
                var newPositions = positions.Select(robot => MoveRobot(grid, robot, move)).ToArray();
                var newInstructions = instructions + 1;
                var key = Key(newPositions);

                if (fewestInstructions.TryGetValue(key, out var known) && known <= newInstructions)
                {
                    continue;
                }

                fewestInstructions[key] = newInstructions;
                queue.Enqueue((newPositions, newInstructions), newInstructions + Estimate(newPositions));
            }
        }

        throw new InvalidOperationException("Robots can never all reach shelters");

        int Estimate((int Y, int X)[] positions) => positions.Max(robot => stepsToShelter[robot]);
    }

    private static Dictionary<(int Y, int X), int> StepsToNearestShelter(GridItem[,] grid)
    {
        var steps = new Dictionary<(int Y, int X), int>();
        var queue = new Queue<(int Y, int X)>();

        foreach (var shelter in grid.Where(x => x == GridItem.Shelter))
        {
            steps[shelter] = 0;
            queue.Enqueue(shelter);
        }

        while (queue.Count > 0)
        {
            var current = queue.Dequeue();

            foreach (var move in Moves)
            {
                var next = MoveRobot(grid, current, move);

                if (steps.TryAdd(next, steps[current] + 1))
                {
                    queue.Enqueue(next);
                }
            }
        }

        return steps;
    }

    private static (int Y, int X) MoveRobot(
        GridItem[,] grid,
        (int Y, int X) robot,
        (int Dy, int Dx) move
    )
    {
        var target = (Y: robot.Y + move.Dy, X: robot.X + move.Dx);

        var canMove =
            target.Y >= 0
            && target.Y < grid.GetLength(0)
            && target.X >= 0
            && target.X < grid.GetLength(1)
            && grid[target.Y, target.X] != GridItem.TimeStone;

        return canMove ? target : robot;
    }

    private static bool AllInShelters(GridItem[,] grid, (int Y, int X)[] positions) =>
        positions.All(robot => grid[robot.Y, robot.X] == GridItem.Shelter)
        && positions.Distinct().Count() == positions.Length;

    private static string Key((int Y, int X)[] positions) => string.Join("|", positions);
}
