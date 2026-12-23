using System;
using System.Collections.Generic;

class Program
{
    static readonly List<string> Log = [];

    static string text = "field";

    static void Run(bool isShown, object value)
    {
        /*|*/if (isShown)
        {
            if (value is string text)
            {
                Log.Add(text);
            }
        }

        text = "after";
    }

    static void Main()
    {
        Run(true, "x");
        Log.Add(text);
        Check(string.Join(",", Log), "x,after");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
