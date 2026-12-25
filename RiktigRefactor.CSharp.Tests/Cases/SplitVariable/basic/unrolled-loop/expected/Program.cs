using System;

class Program
{
    static void Main()
    {
        var points = 0;
        var player = 1;
        if (player == 1)
        {
            points += 10;
        }

        var second = 2;
        if (second == 1)
        {
            points += 10;
        }
        else
        {
            points += second;
        }

        Check(points, 12);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
