using System;
using System.Collections.Generic;

class Program
{
    static readonly List<string> Log = [];

    static void Run(bool isNight)
    {
        int cost;
        /*|*/if (isNight)
        {
            cost = 0;
            Log.Add("cost " + cost);
        }
        else
        {
            cost = 35;
            Log.Add("cost " + cost);
        }

        Log.Add("after");
    }

    static void Main()
    {
        Run(true);
        Run(false);
        Check(string.Join(",", Log), "cost 0,after,cost 35,after");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
