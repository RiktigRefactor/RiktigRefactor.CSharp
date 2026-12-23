using System;

class Program
{
    static string Run(bool a, bool b)
    {
        /*|*/if (a && b)
        {
            return "body";
        }
        else
        {
            return "else";
        }
    }

    static void Main()
    {
        Check(Run(true, true) + Run(true, false) + Run(false, true), "bodyelseelse");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
