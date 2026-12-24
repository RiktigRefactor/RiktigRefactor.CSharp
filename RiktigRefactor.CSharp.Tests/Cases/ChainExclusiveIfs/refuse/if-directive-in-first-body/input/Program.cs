using System;

class Program
{
    static string Run(int points)
    {
        var result = "";
        /*|*/if (points == 0)
        {
    #if TRACE_VALUES
            Console.WriteLine(points);
    #endif
            result += "A";
        }

        if (points == 1)
        {
            result += "B";
        }

        return result;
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
