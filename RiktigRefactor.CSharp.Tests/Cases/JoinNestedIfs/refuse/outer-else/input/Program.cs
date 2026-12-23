using System;

class Program
{
    static string Run(bool a, bool b)
    {
        var result = "none";
        /*|*/if (a)
        {
            if (b)
            {
                result = "body";
            }
        }
        else
        {
            result = "else";
        }

        return result;
    }

    static void Main()
    {
        Check(Run(true, true) + Run(true, false) + Run(false, true), "bodynoneelse");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
