using System;

class Program
{
    static void Main()
    {
        var points = 0;
        points++; points *= 5;

        Check(points, 5);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
