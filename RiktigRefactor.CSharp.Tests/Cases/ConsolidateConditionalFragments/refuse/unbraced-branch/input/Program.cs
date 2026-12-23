using System;
using System.Collections.Generic;

class Program
{
    static readonly List<string> Log = [];

    static void Run(bool isLong)
    {
        /*|*/if (isLong)
            Log.Add("end");
        else
        {
            Log.Add("short");
            Log.Add("end");
        }
    }

    static void Main()
    {
        Run(true);
        Run(false);
        Check(string.Join(",", Log), "end,short,end");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
