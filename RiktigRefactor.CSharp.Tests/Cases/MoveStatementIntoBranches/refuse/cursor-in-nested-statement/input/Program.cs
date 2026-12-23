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
        }
        else
        {
            Log.Add("short");
        }

        foreach (var letter in "ab")
        {
            /*|*/Log.Add(letter.ToString());
        }
    }

    static void Main()
    {
        Run(true);
        Check(string.Join(",", Log), "long,a,b");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
