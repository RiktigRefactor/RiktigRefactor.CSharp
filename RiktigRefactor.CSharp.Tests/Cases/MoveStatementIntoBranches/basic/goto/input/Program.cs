using System;
using System.Collections.Generic;

class Program
{
    static readonly List<string> Log = [];

    static void Run(bool isLong)
    {
        if (isLong)
        {
            Log.Add("long");
            goto last;
        }
        else
        {
            Log.Add("short");
        }

        /*|*/Log.Add("end");
    last:
        Log.Add("last");
    }

    static void Main()
    {
        Run(true);
        Run(false);
        Check(string.Join(",", Log), "long,last,short,end,last");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
