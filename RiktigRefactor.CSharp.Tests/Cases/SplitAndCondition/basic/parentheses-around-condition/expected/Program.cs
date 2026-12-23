using System;

class Program
{
    static string Run(int points)
    {
        if ((points > 3))
        {
            if (points < 9)
            {
                return "body";
            }
        }

        return "none";
    }

    static void Main()
    {
        Check(Run(3) + Run(5) + Run(9), "nonebodynone");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
