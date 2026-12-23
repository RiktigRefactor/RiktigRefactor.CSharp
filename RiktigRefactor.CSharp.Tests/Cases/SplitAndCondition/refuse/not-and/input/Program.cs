using System;

class Program
{
    static string Run(bool a)
    {
        /*|*/if (a)
        {
            return "body";
        }

        return "none";
    }

    static void Main()
    {
        Check(Run(true) + Run(false), "bodynone");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
