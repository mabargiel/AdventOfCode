namespace AdventOfCode.Days.Common;

public record Point(int X, int Y)
{
    public override string ToString()
    {
        return $"{X},{Y}";
    }
};

public record PointF(float X, float Y);
