using System;

class Program
{
    static void Main()
    {
        var points = 1;
        if (points == 7)
        {
            points = 8;
        } // not seven
        else /*|*/if (false)
        {
            points = 2;
        }

        Check(points, 1);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
