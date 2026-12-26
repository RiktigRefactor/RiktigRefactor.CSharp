using System;

class Program
{
    static void Main()
    {
        var round = 0;
        var points = 0;
        while (round++ < 3)
            /*|*/if (true)
            {
                points++;
                points++;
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
