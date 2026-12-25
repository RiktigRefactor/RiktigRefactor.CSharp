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
        else /*|*/if (!(1 == 2))
        {
            points = 2;
        }
        else if (points == 1)
        {
            points = 3;
        }
        else
        {
            points = 4;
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
