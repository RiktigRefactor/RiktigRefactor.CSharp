using System;

record Shape
{
    public int /*|*/X { get; init; } = 5;
}

record Point(int X, int Y) : Shape;

class Program
{
    static void Main()
    {
        var (x, y) = new Point(1, 2);
        Console.WriteLine(x + " " + y);
    }
}
