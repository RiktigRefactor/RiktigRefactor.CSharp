using System;
using System.Collections.Generic;

class Program
{
    static readonly List<string> Log = [];

    static void Run(bool isLong, dynamic value)
    {
        /*|*/if (isLong)
        {
            Log.Add("long");
            Log.Add(int.TryParse("5", out _) + value.ToString() + new { Name = "a" }.Name);
        }
        else
        {
            Log.Add(int.TryParse("5", out _) + value.ToString() + new { Name = "a" }.Name);
        }
    }

    static void Main()
    {
        Run(true, 1);
        Run(false, 2);
        Check(string.Join(",", Log), "long,True1a,True2a");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
