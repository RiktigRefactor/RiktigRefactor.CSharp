using System;

class Program
{
    static void Main()
    {
        var points = 0;

        // Before.
        /*|*/if (1 == 1 /* always */)
        {
            // First.
            points++; // One.

            // Last.
        } // Then.
        else
        {
            // Never.
            points = 9;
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
