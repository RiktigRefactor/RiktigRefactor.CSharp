using System;

class Program
{
    static string Run(bool a, bool b)
    {
        /*|*/if ((a || // or not
                false) // first
            // second
            && Math.Max(/* zero */ 0, b ? 1 : 0) > 0
            && b.Equals(true /* third */) /* last */)
        {
            return "body";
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
