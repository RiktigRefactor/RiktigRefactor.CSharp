using System;

class Program
{
    static string Run(int points, string name)
    {
        if (points > 3)
        {
            if (name.StartsWith(
                "a", StringComparison.Ordinal)
            && name.Length > 1)
            {
                return "body";
            }
        }

        return "none";
    }

    static void Main()
    {
        Check(Run(4, "ab") + Run(4, "a") + Run(4, "bb") + Run(3, "ab"), "bodynonenonenone");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
