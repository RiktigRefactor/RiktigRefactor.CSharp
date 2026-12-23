using System;
using System.Collections.Generic;

class Program
{
    static readonly List<string> Log = [];

    static void Run(bool isLong)
    {
        /*|*/if (isLong)
        {
            Log.Add("long");
            Log.Add( string.Concat("e",
                "nd"));
        }
        else
        {
            Log.Add(string.Concat("e", "nd"));
        }
    }

    static void Main()
    {
        Run(true);
        Run(false);
        Check(string.Join(",", Log), "long,end,end");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
