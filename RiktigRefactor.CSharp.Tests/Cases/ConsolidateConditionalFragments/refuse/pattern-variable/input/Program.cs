using System;
using System.Collections.Generic;

class Program
{
    static readonly List<string> Log = [];

    static void Run(bool isLong, object value)
    {
        /*|*/if (isLong)
        {
            Log.Add("long");
            if (value is string text)
            {
                Log.Add(text);
            }
        }
        else
        {
            if (value is string text)
            {
                Log.Add(text);
            }
        }
    }

    static void Main()
    {
        Run(true, "a");
        Run(false, "b");
        Check(string.Join(",", Log), "long,a,b");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
