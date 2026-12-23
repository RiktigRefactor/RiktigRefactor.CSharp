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
            Log.Add("long");
        }
        else
        {
            var text = "short";
            Log.Add(text);
        }

        /*|*/text = "end";
    }

    static void Main()
    {
        Run(false);
        Log.Add(text);
        Check(string.Join(",", Log), "short,end");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
