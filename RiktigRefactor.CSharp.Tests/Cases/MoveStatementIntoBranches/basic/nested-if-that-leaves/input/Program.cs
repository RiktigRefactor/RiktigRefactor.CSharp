using System;
using System.Collections.Generic;

class Program
{
    static readonly List<string> Log = [];

    static void Run(bool isLong)
    {
        if (isLong)
        {
            if (Log.Count > 0)
            {
                return;
            }
            else
            {
                throw new InvalidOperationException();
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
        Run(false);
        Run(true);
        Check(string.Join(",", Log), "short,end");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
