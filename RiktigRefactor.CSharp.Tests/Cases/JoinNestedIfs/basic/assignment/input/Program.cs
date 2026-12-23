using System;

class Program
{
    static string Run(bool first, bool second)
    {
        bool a;
        bool b = false;
        var result = "none";
        /*|*/if (a = first)
        {
            if (b = second)
            {
                result = "body";
            }
        }

        return result + a + b;
    }

    static void Main()
    {
        Check(Run(true, true) + Run(true, false) + Run(false, true), "bodyTrueTruenoneTrueFalsenoneFalseFalse");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
