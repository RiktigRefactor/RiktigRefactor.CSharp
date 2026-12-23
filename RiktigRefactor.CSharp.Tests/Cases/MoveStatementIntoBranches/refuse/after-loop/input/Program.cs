using System;
using System.Collections.Generic;

class Program
{
    static readonly List<string> Log = [];

    static void Run(string words)
    {
        foreach (var word in words)
        {
            Log.Add(word.ToString());
        }

        /*|*/Log.Add("end");
    }

    static void Main()
    {
        Run("ab");
        Check(string.Join(",", Log), "a,b,end");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
