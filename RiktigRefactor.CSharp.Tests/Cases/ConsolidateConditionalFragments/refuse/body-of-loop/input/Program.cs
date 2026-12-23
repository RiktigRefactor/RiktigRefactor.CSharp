using System;
using System.Collections.Generic;

class Program
{
    static readonly List<string> Log = [];

    static void Run(string words)
    {
        foreach (var word in words)
            /*|*/if (word == 'a')
            {
                Log.Add("a");
                Log.Add("end");
            }
            else
            {
                Log.Add("end");
            }
    }

    static void Main()
    {
        Run("ab");
        Check(string.Join(",", Log), "a,end,end");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
