using System;
using System.Collections.Generic;

class Program
{
    static readonly List<string> Log = [];

    static void End() => Log.Add("method");

    static void Run(bool isLong)
    {
        if (isLong)
        {
            End();
            void End() => Log.Add("local");
        }
        else
        {
            Log.Add("short");
        }

        /*|*/End();
    }

    static void Main()
    {
        Run(true);
        Run(false);
        Check(string.Join(",", Log), "local,method,short,method");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
