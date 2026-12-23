using System;

class Program
{
    static string Run(bool x, bool a, bool b)
    {
        var result = "none";
        if (x) { if (a)
        {
            if (b) result = "body";
        } } else result = "else";
        return result;
    }

    static void Main()
    {
        Check(Run(true, true, true) + Run(true, true, false) + Run(true, false, true) + Run(false, true, true), "bodynonenoneelse");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
