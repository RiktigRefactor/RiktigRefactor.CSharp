using System;
using System.Collections.Generic;
using System.Threading.Tasks;

class Program
{
    static readonly List<string> Log = [];

    class Resource : IAsyncDisposable
    {
        public ValueTask DisposeAsync()
        {
            Log.Add("disposed");
            return default;
        }
    }

    static async Task Run(bool isOpen)
    {
        /*|*/if (isOpen)
        {
            First: Second: await using var resource = new Resource();
            Log.Add("end");
        }
        else
        {
            Log.Add("end");
        }
    }

    static async Task Main()
    {
        await Run(true);
        await Run(false);
        Check(string.Join(",", Log), "end,disposed,end");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
