using System;
using System.Collections.Generic;

class Program
{
    static readonly List<string> Log = [];

    class Resource : IDisposable
    {
        public void Dispose() => Log.Add("disposed");
    }

    static void Run(bool isOpen)
    {
        if (isOpen)
        {
            using var resource = new Resource();
            Log.Add("open");
            return;
        }
        else
        {
            Log.Add("closed");
        }

        /*|*/Log.Add("end");
    }

    static void Main()
    {
        Run(true);
        Run(false);
        Check(string.Join(",", Log), "open,disposed,closed,end");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
