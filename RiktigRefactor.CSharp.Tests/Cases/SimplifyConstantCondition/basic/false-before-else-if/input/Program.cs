using System;

class Program
{
    static void Main()
    {
        var points = 1;
        /*|*/if (1 > 2)
        {
            points = 9;
        }
        else if (points == 1)
        {
            points = 2;
        }
        else
        {
            points = 3;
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
