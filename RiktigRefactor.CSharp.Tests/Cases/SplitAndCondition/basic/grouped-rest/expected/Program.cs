using System;

class Program
{
    static string Run(int points, bool isPaid, bool isGift)
    {
        if (points > 3)
        {
            if ((isPaid || isGift))
            {
                return "body";
            }
        }

        return "none";
    }

    static void Main()
    {
        Check(Run(4, false, true) + Run(4, false, false) + Run(3, true, true), "bodynonenone");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
