using System;

record struct Point(int X, int Y)
{
    public int /*|*/X = X * 2;
}

class Program
{
    static void Main()
    {
        var (x, y) = new Point(1, 2);
        Console.WriteLine(x + " " + y);
        if (x != 2 || y != 2)
        {
            throw new Exception("Expected (2, 2) but was (" + x + ", " + y + ")");
        }
    }
}
