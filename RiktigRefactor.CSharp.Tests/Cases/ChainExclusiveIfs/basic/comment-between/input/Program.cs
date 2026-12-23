using System;

class Program
{
    static string Run(int points)
    {
        var result = "";
        /*|*/if (points == 0)
        {
            result = "Love";
        } // No points.

        // One point.
        if (points == 1)
            result = "Fifteen";

        return result;
    }

    static void Main()
    {
        Check(Run(0) + Run(1), "LoveFifteen");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
