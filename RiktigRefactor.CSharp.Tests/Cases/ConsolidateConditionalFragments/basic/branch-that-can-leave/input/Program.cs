using System;
using System.Collections.Generic;

class Program
{
    static readonly List<string> Log = [];

    static void Run(int points)
    {
        /*|*/if (points > 3)
        {
            if (points > 9)
            {
                return;
            }

            Log.Add("big");
            Log.Add("end");
        }
        else
        {
            Log.Add("small");
            Log.Add("end");
        }
    }

    static void Main()
    {
        Run(1);
        Run(5);
        Run(10);
        Check(string.Join(",", Log), "small,end,big,end");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
