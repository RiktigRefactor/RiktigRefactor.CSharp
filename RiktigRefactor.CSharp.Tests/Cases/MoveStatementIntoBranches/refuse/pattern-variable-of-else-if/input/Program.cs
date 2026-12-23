using System;
using System.Collections.Generic;

class Program
{
    static readonly List<string> Log = [];

    static string text = "field";

    static void Run(object value)
    {
        if (value is int)
        {
            Log.Add("number");
        }
        else if (value is string text)
        {
            Log.Add(text);
        }
        else
        {
            Log.Add("other");
        }

        /*|*/text = "end";
    }

    static void Main()
    {
        Run("long");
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
