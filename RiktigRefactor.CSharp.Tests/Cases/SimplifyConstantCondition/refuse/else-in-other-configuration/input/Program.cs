using System;

class Program
{
    static void Main()
    {
        var points = 0;
        /*|*/if (true)
        {
            points++;
        }
        #if WITH_ELSE
        else
        {
            points = 9;
        }
        #endif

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
