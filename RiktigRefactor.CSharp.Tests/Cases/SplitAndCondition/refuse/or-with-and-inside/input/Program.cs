using System;

class Program
{
    static string Run(bool a, bool b, bool c)
    {
        /*|*/if (a || b && c)
        {
            return "body";
        }

        return "none";
    }

    static void Main()
    {
        Check(Run(true, false, false) + Run(false, true, true) + Run(false, true, false), "bodybodynone");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
