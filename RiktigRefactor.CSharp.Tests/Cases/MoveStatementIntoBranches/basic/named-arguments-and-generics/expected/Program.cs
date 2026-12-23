using System;
using System.Collections.Generic;

class Program
{
    static readonly List<string> Log = [];

    static T Pick<T>(T first, T second, bool isFirst) => isFirst ? first : second;

    static void Run(bool isLong)
    {
        if (isLong)
        {
            Log.Add("long");
            Add(text: Pick<object>(second: 1, first: "a", isFirst: isLong).ToString()!);
        }
        else
        {
            Log.Add("short");
            Add(text: Pick<object>(second: 1, first: "a", isFirst: isLong).ToString()!);
        }
        void Add(string text) => Log.Add(text);
    }

    static void Main()
    {
        Run(true);
        Run(false);
        Check(string.Join(",", Log), "long,a,short,1");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
