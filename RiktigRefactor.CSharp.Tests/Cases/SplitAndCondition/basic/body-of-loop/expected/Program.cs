using System;
using System.Collections.Generic;

class Program
{
    static readonly List<string> Log = [];

    static void Run(string[] words)
    {
        foreach (var word in words)
            if (word.Length > 1)
            {
                if (word[0] == 'a')
                    Log.Add(word);
            }
    }

    static void Main()
    {
        Run(["a", "ab", "bc", "ac"]);
        Check(string.Join(",", Log), "ab,ac");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
