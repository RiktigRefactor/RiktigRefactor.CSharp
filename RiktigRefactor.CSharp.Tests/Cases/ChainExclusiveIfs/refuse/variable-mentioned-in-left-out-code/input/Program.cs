using System;

class Program
{
    static string Run(int points)
    {
        var result = "";
    #if TRACE_VALUES
        ref var alias = ref points;
    #else
        var alias = 5;
    #endif
        /*|*/if (points == 0)
        {
            result += "A";
            alias = 1;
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
