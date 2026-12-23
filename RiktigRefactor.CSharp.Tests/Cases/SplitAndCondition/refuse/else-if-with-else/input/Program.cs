using System;

class Program
{
    static string Run(bool x, bool a, bool b)
    {
        var result = "";
        if (x)
        {
            result = "x";
        }
        else /*|*/if (a && b)
        {
            result = "body";
        }
        else
        {
            result = "else";
        }

        return result;
    }

    static void Main()
    {
        Check(Run(true, true, true) + Run(false, true, true) + Run(false, true, false), "xbodyelse");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
