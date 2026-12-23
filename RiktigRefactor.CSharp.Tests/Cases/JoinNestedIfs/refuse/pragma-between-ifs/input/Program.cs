using System;

class Program
{
    static string Run(bool a, bool b)
    {
        /*|*/if (a)
        {
    #pragma warning disable CS0219
            if (b)
            {
                var unused = 1;
                return "body";
            }
    #pragma warning restore CS0219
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
