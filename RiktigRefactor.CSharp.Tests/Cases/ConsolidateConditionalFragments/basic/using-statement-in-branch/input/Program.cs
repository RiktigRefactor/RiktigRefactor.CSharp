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
        /*|*/if (isOpen)
        {
            using (new Resource())
            {
                Log.Add("open");
            }

            Log.Add("end");
        }
        else
        {
            Log.Add("end");
        }
    }

    static void Main()
    {
        Run(true);
        Run(false);
        Check(string.Join(",", Log), "open,disposed,end,end");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
