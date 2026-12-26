using System;

class Program
{
    static int Run(bool isOpen)
    {
        var points = 1;
        if (!isOpen)
        {
            // Closed.
            return 7; // Seven.
        }
        // Open.
        points = 5; // Five.

        return points;
    }

    static void Main()
    {
        Check(Run(true), 5);
        Check(Run(false), 7);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
