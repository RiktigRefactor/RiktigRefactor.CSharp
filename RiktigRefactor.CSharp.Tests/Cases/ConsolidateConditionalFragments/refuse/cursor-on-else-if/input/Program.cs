using System;
using System.Collections.Generic;

class Program
{
    static readonly List<string> Log = [];

    static void Run(int points)
    {
        if (points == 0)
        {
            Log.Add("zero");
        }
        else /*|*/if (points == 1)
        {
            Log.Add("end");
        }
        else
        {
            Log.Add("end");
        }
    }

    static void Main()
    {
        Run(0);
        Run(1);
        Check(string.Join(",", Log), "zero,end");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
