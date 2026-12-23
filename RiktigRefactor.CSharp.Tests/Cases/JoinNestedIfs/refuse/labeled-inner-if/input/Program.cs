using System;
using System.Collections.Generic;

class Program
{
    static readonly List<string> Log = [];

    static void Run(bool a, int rounds)
    {
        /*|*/if (a)
        {
        again:
            if (rounds > 0)
            {
                Log.Add("round");
                rounds--;
                goto again;
            }
        }
    }

    static void Main()
    {
        Run(true, 2);
        Check(string.Join(",", Log), "round,round");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
