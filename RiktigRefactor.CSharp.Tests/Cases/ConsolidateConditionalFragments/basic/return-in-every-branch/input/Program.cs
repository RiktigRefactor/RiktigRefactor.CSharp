using System;

class Program
{
    static string Run(bool isLong)
    {
        string result;
        /*|*/if (isLong)
        {
            result = "long";
            return result;
        }
        else
        {
            result = "short";
            return result;
        }
    }

    static void Main()
    {
        Check(Run(true) + Run(false), "longshort");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
