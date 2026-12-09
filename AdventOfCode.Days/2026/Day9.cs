using System;
using System.Linq;

namespace AdventOfCode.Days._2026;

public class Day9 : AdventDay<char[,], long, long>
{
    public override char[,] ParseRawInput(string rawInput)
    {
        var rows = rawInput.Trim().Split(Environment.NewLine);
        var colsCount = rows[0].Length;
        var parsedInput = new char[rows.Length, colsCount];

        for (var i = 0; i < rows.Length; i++)
        {
            for (var j = 0; j < colsCount; j++)
            {
                parsedInput[i, j] = rows[i][j];
            }
        }

        return parsedInput;
    }

    public override long Part1(char[,] input)
    {
        FillTraces(input);

        return CalculatePrintTime(input);
    }

    public override long Part2(char[,] input)
    {
        var solved = Solve(input) ?? throw new InvalidOperationException("No single loop found");

        return CalculatePrintTime(solved);
    }

    private static long CalculatePrintTime(char[,] grid)
    {
        var rows = grid.GetLength(0);
        var cols = grid.GetLength(1);

        long totalTime = 0;

        for (var i = 0; i < rows; i++)
        {
            for (var j = 0; j < cols; j++)
            {
                totalTime += (1 + i + j * 1000) * PrintTimeOfShape(grid[i, j]);
            }
        }

        return totalTime;
    }

    private static int PrintTimeOfShape(char shape) =>
        shape switch
        {
            '|' => 2,
            '-' => 3,
            'F' => 5,
            '7' => 7,
            'L' => 11,
            'J' => 13,
            _ => 0,
        };

    private static char[,]? Solve(char[,] grid)
    {
        FillTraces(grid);

        if (HasContradiction(grid))
        {
            return null;
        }

        var damagedTile = FindMostConstrainedDamagedTile(grid);
        if (damagedTile is null)
        {
            return grid;
        }

        var (row, col) = damagedTile.Value;

        foreach (var shape in PossibleShapes(grid, row, col))
        {
            var copy = (char[,])grid.Clone();
            copy[row, col] = shape;

            var solved = Solve(copy);
            if (solved is not null)
            {
                return solved;
            }
        }

        return null;
    }

    private static void FillTraces(char[,] grid)
    {
        var rows = grid.GetLength(0);
        var cols = grid.GetLength(1);
        var needsUpdate = true;

        while (needsUpdate)
        {
            needsUpdate = false;

            for (var row = 0; row < rows; row++)
            {
                for (var col = 0; col < cols; col++)
                {
                    if (grid[row, col] != '.')
                    {
                        continue;
                    }

                    var sides = new[]
                    {
                        SideOf(grid, row - 1, col, Up),
                        SideOf(grid, row, col + 1, Right),
                        SideOf(grid, row + 1, col, Down),
                        SideOf(grid, row, col - 1, Left),
                    };

                    var connected = Directions.Where(d => sides[d] == Side.Connected).ToArray();
                    var blocked = Directions.Where(d => sides[d] == Side.Blocked).ToArray();

                    int[] shapeSides;
                    if (connected.Length == 2)
                    {
                        shapeSides = connected;
                    }
                    else if (blocked.Length == 2)
                    {
                        shapeSides = [.. Directions.Except(blocked)];
                    }
                    else
                    {
                        continue;
                    }

                    grid[row, col] = ShapeFor(shapeSides[0], shapeSides[1]);
                    needsUpdate = true;
                }
            }
        }
    }

    private static bool HasContradiction(char[,] grid)
    {
        for (var row = 0; row < grid.GetLength(0); row++)
        {
            for (var col = 0; col < grid.GetLength(1); col++)
            {
                var tile = grid[row, col];

                switch (tile)
                {
                    case '#':
                        continue;
                    case '.' when PossibleShapes(grid, row, col).Length == 0:
                        return true;
                    case '.':
                        continue;
                }

                var sides = SidesOf(grid, row, col);
                if (ConnectsTo(tile).Any(direction => sides[direction] == Side.Blocked))
                {
                    return true;
                }
            }
        }

        return HasClosedLoopSmallerThanBoard(grid);
    }

    private static bool HasClosedLoopSmallerThanBoard(char[,] grid)
    {
        var rows = grid.GetLength(0);
        var cols = grid.GetLength(1);
        var tilesOnBoard = grid.Cast<char>().Count(tile => tile != '#');

        var visited = new bool[rows, cols];

        for (var startRow = 0; startRow < rows; startRow++)
        {
            for (var startCol = 0; startCol < cols; startCol++)
            {
                var startTile = grid[startRow, startCol];
                if (startTile is '#' or '.' || visited[startRow, startCol])
                {
                    continue;
                }

                var (row, col) = (startRow, startCol);
                var direction = ConnectsTo(startTile)[0];
                var loopLength = 0;

                while (true)
                {
                    visited[row, col] = true;
                    loopLength++;

                    row += RowStep[direction];
                    col += ColStep[direction];

                    if (grid[row, col] == '.')
                    {
                        break;
                    }

                    if (row == startRow && col == startCol)
                    {
                        if (loopLength < tilesOnBoard)
                        {
                            return true;
                        }

                        break;
                    }

                    var cameFrom = (direction + 2) % 4;
                    direction = ConnectsTo(grid[row, col]).First(d => d != cameFrom);
                }
            }
        }

        return false;
    }

    private static (int Row, int Col)? FindMostConstrainedDamagedTile(char[,] grid)
    {
        (int Row, int Col)? best = null;
        var fewestShapes = int.MaxValue;

        for (var row = 0; row < grid.GetLength(0); row++)
        {
            for (var col = 0; col < grid.GetLength(1); col++)
            {
                if (grid[row, col] != '.')
                {
                    continue;
                }

                var shapesCount = PossibleShapes(grid, row, col).Length;
                if (shapesCount >= fewestShapes)
                {
                    continue;
                }

                fewestShapes = shapesCount;
                best = (row, col);
            }
        }

        return best;
    }

    private static char[] PossibleShapes(char[,] grid, int row, int col)
    {
        var sides = SidesOf(grid, row, col);

        return
        [
            .. "|-F7LJ".Where(shape =>
                Directions.All(direction =>
                    ConnectsTo(shape).Contains(direction)
                        ? sides[direction] != Side.Blocked
                        : sides[direction] != Side.Connected
                )
            ),
        ];
    }

    private static Side[] SidesOf(char[,] grid, int row, int col) =>
        [
            SideOf(grid, row - 1, col, Up),
            SideOf(grid, row, col + 1, Right),
            SideOf(grid, row + 1, col, Down),
            SideOf(grid, row, col - 1, Left),
        ];

    private static Side SideOf(char[,] grid, int row, int col, int directionFromMe)
    {
        if (row < 0 || row >= grid.GetLength(0) || col < 0 || col >= grid.GetLength(1))
        {
            return Side.Blocked;
        }

        var neighbour = grid[row, col];

        switch (neighbour)
        {
            case '#':
                return Side.Blocked;
            case '.':
                return Side.Unknown;
            default:
            {
                var directionBackToMe = (directionFromMe + 2) % 4;

                return ConnectsTo(neighbour).Contains(directionBackToMe)
                    ? Side.Connected
                    : Side.Blocked;
            }
        }
    }

    private static int[] ConnectsTo(char tile) =>
        tile switch
        {
            '|' => [Up, Down],
            '-' => [Left, Right],
            'F' => [Down, Right],
            '7' => [Down, Left],
            'L' => [Up, Right],
            'J' => [Up, Left],
            _ => [],
        };

    private static char ShapeFor(int sideA, int sideB) =>
        "|-F7LJ".First(tile =>
            ConnectsTo(tile).Contains(sideA) && ConnectsTo(tile).Contains(sideB)
        );

    private const int Up = 0;
    private const int Right = 1;
    private const int Down = 2;
    private const int Left = 3;
    private static readonly int[] Directions = [Up, Right, Down, Left];
    private static readonly int[] RowStep = [-1, 0, 1, 0];
    private static readonly int[] ColStep = [0, 1, 0, -1];

    private enum Side
    {
        Unknown,
        Connected,
        Blocked,
    }
}
