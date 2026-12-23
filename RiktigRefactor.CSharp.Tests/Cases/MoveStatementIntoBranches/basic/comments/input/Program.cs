using System;
using System.Collections.Generic;

class Program
{
    static readonly List<string> Log = [];

    static void Run(bool isLong)
    {
        if (isLong)
        {
            Log.Add("long"); // long
            // Nothing more.
        }
        else
        {
            Log.Add("short");
        } // if

        // The end,
        // at last.
        /*|*/Log.Add(
            "end"); // done

        // After.
        Log.Add("after");
    }

    static void Main()
    {
        Run(true);
        Run(false);
        Check(string.Join(",", Log), "long,end,after,short,end,after");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
