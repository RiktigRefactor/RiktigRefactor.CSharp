using System;

class Program
{
    static Func<int> MakeAdder(Point point)
    {
        return () => point.X + point.Y;
    }

    static void Main()
    {
        var adder = MakeAdder(new Point(3, 4));
        Check(adder(), 7);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}

public record Point(int X, int Y);
