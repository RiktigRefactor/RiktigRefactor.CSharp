using System;

class Program
{
    static bool IsNot(bool value) => !value;

    static string Run(bool a, bool b, bool c)
    {
        if (IsNot(a && b))
        {
            if (c)
            {
                return "body";
            }
        }

        return "none";
    }

    static void Main()
    {
        Check(Run(true, false, true) + Run(true, true, true) + Run(false, true, false), "bodynonenone");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
