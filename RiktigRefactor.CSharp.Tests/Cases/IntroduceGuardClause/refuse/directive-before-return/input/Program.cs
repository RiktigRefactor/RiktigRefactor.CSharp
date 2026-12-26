using System;

class Program
{
    static int Run(bool isOpen)
    {
        var points = 1;
        /*|*/if (isOpen)
        {
            points++;
        }

        #if WITH_POINTS
        points += 5;
        #endif
        return points;
    }

    static void Main()
    {
        Check(Run(true), 2);
        Check(Run(false), 1);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
