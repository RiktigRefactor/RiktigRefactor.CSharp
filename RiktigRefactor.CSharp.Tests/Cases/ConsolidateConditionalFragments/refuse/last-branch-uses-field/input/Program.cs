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
            Log.Add(text);
        }
    }

    static void Main()
    {
        Run(true);
        Run(false);
        Check(string.Join(",", Log), "long,field");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
