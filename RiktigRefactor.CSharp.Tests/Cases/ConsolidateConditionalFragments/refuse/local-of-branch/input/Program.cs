using System;
using System.Collections.Generic;

class Program
{
    static readonly List<string> Log = [];

    static string text = "field";

    static void Run(bool isLong)
    {
        /*|*/if (isLong)
        {
            var text = "long";
            Log.Add(text);
        }
        else
        {
            var text = "short";
            Log.Add(text);
        }
    }

    static void Main()
    {
        Run(true);
        Run(false);
        Log.Add(text);
        Check(string.Join(",", Log), "long,short,field");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
