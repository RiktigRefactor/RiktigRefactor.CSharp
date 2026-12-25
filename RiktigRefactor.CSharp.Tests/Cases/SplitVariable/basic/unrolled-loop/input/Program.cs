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

        /*|*/player = 2;
        if (player == 1)
        {
            points += 10;
        }
        else
        {
            points += player;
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
