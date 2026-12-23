using System;

class Program
{
    static string Run(bool a, bool b)
    {
        /*|*/if (a)
        {
            if (b)
            {
                return "body";
            }
            else
            {
                return "else";
            }
        }

        return "none";
    }

    static void Main()
    {
        Check(Run(true, true) + Run(true, false) + Run(false, true), "bodyelsenone");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
