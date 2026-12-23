using System;
using System.Collections.Generic;

class Program
{
    static readonly List<string> Log = [];

    static void Run(bool isLong)
    {
        if (isLong)
        {
            while (true)
            {
                Log.Add("long");
                if (Log.Count > 1)
                {
                    return;
                }
            }
        }
        else
        {
            Log.Add("short");
        }

        /*|*/Log.Add("end");
    }

    static void Main()
    {
        Run(true);
        Run(false);
        Check(string.Join(",", Log), "long,long,short,end");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
