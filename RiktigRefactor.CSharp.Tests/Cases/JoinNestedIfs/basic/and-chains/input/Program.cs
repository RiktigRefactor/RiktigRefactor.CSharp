using System;

class Program
{
    static string Run(bool a, bool b, bool c)
    {
        /*|*/if (a && b)
        {
            if (c && a)
            {
                return "1";
            }
        }

        return "0";
    }

    static void Main()
    {
        var result = "";
        foreach (var a in new[] { true, false })
        {
            foreach (var b in new[] { true, false })
            {
                result += Run(a, b, true) + Run(a, b, false);
            }
        }

        Check(result, "10000000");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
