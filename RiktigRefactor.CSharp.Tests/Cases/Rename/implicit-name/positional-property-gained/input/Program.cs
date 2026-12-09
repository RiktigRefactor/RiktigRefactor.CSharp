using System;

record Point(int X, int Y)
{
    public int /*|*/Z { get; init; } = X * 2;
}

class Program
{
    static void Main()
    {
        var (x, y) = new Point(1, 2);
        Console.WriteLine(x + " " + y);

        var point = new Point(1, 2);
        if (point.Z != 2 || point.X != 1)
            throw new Exception("Point was changed: " + point.X + " " + point.Z);
    }
}
