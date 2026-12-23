using System;

class Program
{
    static string Run(int points)
    {
        if (points == 0)
        {
    #pragma warning disable CS0219
            var unused = 1;
    #pragma warning restore CS0219
            return "A";
        }
        else if (points == 1)
        {
            return "B";
        }

        return "";
    }

    static void Main()
    {
        Check(Run(0) + Run(1), "AB");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
