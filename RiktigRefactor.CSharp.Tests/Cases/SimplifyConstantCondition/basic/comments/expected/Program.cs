using System;

class Program
{
    static void Main()
    {
        var points = 0;

        // Before.
        // First.
        points++; // One.

        // Last.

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
