using System;
using System.Collections.Generic;

class Program
{
    static readonly List<string> Log = [];

    static void Run(bool isLong)
    {
        if (isLong)
        {
            return;
        }
        else
        {
            throw new InvalidOperationException();
        }

        /*|*/Log.Add("end");
    }

    static void Main()
    {
        Run(true);
        Check(string.Join(",", Log), "");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
