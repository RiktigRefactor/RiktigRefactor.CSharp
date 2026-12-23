using System;

class Program
{
    const bool IsOn = true;

    static string Run(bool b)
    {
        /*|*/if (IsOn)
        {
            if (b)
            {
                return "body";
            }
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
