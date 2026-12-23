using System;
using System.Collections.Generic;

class Program
{
    static readonly List<string> Log = [];

    static string text = "field";

    static void Run(object value)
    {
        /*|*/if (value is int)
        {
            Log.Add(text);
        }
        else if (value is string text && text.Length > 1)
        {
            Log.Add(text);
        }
        else
        {
            text = "other";
            Log.Add(text);
        }
    }

    static void Main()
    {
        Run(1);
        Run("long");
        Run("s");
        Log.Add(text);
        Check(string.Join(",", Log), "field,long,other,field");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
