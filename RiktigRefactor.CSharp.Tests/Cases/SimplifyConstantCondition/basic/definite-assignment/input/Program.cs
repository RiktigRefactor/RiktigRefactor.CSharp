using System;

class Program
{
    static int Choose()
    {
        int points;
        /*|*/if (true)
        {
            points = 3;
        }

        return points;
    }

    static void Main()
    {
        Check(Choose(), 3);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
