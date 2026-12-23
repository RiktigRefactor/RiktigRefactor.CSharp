using System;

class Program
{
    static string Run(int points)
    {
        var result = "";
        /*|*/if (-1 == points)
        {
            result += "A";
        }
        if ((points) == (+1))
        {
            result += "B";
        }

        return result;
    }

    static void Main()
    {
        Check(Run(-1) + Run(1) + Run(0), "AB");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
