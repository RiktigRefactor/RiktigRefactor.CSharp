using System;
using System.Collections.Generic;

class Program
{
    static readonly List<string> Log = [];

    static void Run(bool a, bool b)
    {
        /*|*/if (a)
        {
            if (b)
            {
                Log.Add("body");
            }

            Log.Add("after");
        }
    }

    static void Main()
    {
        Run(true, true);
        Run(true, false);
        Check(string.Join(",", Log), "body,after,after");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
