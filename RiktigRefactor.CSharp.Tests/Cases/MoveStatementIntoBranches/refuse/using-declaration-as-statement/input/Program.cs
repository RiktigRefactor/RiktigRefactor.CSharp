using System;
using System.Collections.Generic;

class Program
{
    static readonly List<string> Log = [];

    class Resource : IDisposable
    {
        public void Dispose() => Log.Add("disposed");
    }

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

        /*|*/using var resource = new Resource();
        Log.Add("end");
    }

    static void Main()
    {
        Run(true);
        Run(false);
        Check(string.Join(",", Log), "long,end,disposed,short,end,disposed");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
