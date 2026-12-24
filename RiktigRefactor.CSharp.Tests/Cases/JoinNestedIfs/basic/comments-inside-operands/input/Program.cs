using System;

class Program
{
    static string Run(bool a, bool b)
    {
        /*|*/if (/* before */ Math.Max(/* zero */ 0, a ? 1 : 0) > 0 /* after */)
        {
            if (b || // or not
                !a /* end */)
            {
                return "body";
            }
        }

        return "none";
    }

    static void Main()
    {
        Check(Run(true, true) + Run(true, false), "bodynone");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
