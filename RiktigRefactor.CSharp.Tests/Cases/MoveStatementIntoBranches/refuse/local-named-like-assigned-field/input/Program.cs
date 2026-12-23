using System;
using System.Collections.Generic;

class Program
{
    static readonly List<string> Log = [];

    static string text = "field";

    static void Run(bool isLong)
    {
        if (isLong)
        {
            var text = "long";
            Log.Add(text);
        }
        else
        {
            Log.Add("short");
        }

        /*|*/text = "end";
    }

    static void Main()
    {
        Run(true);
        Log.Add(text);
        Check(string.Join(",", Log), "long,end");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
