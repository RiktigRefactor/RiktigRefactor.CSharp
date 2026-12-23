using System;
using System.Collections.Generic;

class Program
{
    static readonly List<string> Log = [];

    static bool Get(string text, out int number)
    {
        Log.Add(text);
        return int.TryParse(text, out number);
    }

    static void Run(bool isLong)
    {
        /*|*/if (isLong)
        {
            Log.Add("long");
            Get("5", out var number);
        }
        else
        {
            Get("5", out var number);
        }
    }

    static void Main()
    {
        Run(true);
        Run(false);
        Check(string.Join(",", Log), "long,5,5");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
