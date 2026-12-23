using System;

class Program
{
    static string Run(bool a, bool b)
    {
        if (a && b)
        {
            /*|*/return "body";
        }

        return "none";
    }

    static void Main()
    {
        Check(Run(true, true) + Run(false, true), "bodynone");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
