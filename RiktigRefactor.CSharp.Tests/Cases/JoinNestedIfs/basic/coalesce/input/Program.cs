using System;

class Program
{
    static string Run(bool? a, bool? b)
    {
        /*|*/if (a ?? true)
        {
            if (b ?? false)
            {
                return "body";
            }
        }

        return "none";
    }

    static void Main()
    {
        Check(Run(true, false) + Run(true, true) + Run(null, true) + Run(false, true), "nonebodybodynone");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
