using System;

record Point(int /*|*/X, int Y)
{
    public int X { get; init; } = X * 2;
}

class Program
{
    static void Main()
    {
        var (x, y) = new Point(1, 2);
        Console.WriteLine(x + " " + y);
        if (x != 2 || y != 2) throw new Exception("Deconstruct must return the explicit property X, not the constructor argument.");
    }
}
