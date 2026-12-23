using System;

class Program
{
    static string Run(int points)
    {
        var result = "none";
        // Only in between.
        if (points > 3)
        {
            if (points < 9) // the usual
            {
                // The body.
                result = "body"; // set
            } // done
        }

        return result;
    }

    static void Main()
    {
        Check(Run(3) + Run(5), "nonebody");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
