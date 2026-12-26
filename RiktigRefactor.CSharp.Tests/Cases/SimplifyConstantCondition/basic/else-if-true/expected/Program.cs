using System;

class Program
{
    static void Main()
    {
        var points = 1;
        if (points == 7)
        {
            points = 8;
        }
        else
        {
            points = 2;
        }

        Check(points, 2);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
