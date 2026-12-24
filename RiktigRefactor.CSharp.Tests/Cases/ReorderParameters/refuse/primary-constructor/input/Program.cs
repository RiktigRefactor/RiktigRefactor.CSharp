using System;

record Point(int X, int Y);

class Program
{
    static void Main()
    {
        var (x, y) = new /*|*/Point(1, 2);
        Check(x + " " + y, "1 2");
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
