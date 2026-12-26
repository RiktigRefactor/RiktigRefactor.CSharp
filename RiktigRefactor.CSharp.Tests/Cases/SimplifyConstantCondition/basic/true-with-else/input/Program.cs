using System;

class Program
{
    static void Main()
    {
        var points = 0;
        /*|*/if (1 == 1)
        {
            points += 2;
            points *= 3;
        }
        else
        {
            points = 9;
        }

        Check(points, 6);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
