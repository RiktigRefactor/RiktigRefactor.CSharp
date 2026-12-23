using System;
using System.Collections.Generic;
using System.Threading.Tasks;

class Program
{
    static readonly List<string> Log = [];

    static async Task Run(bool isLong)
    {
        /*|*/if (isLong)
        {
            Log.Add("long");
            await Task.Yield();
        }
        else
        {
            await Task.Yield();
        }

        Log.Add("after");
    }

    static async Task Main()
    {
        await Run(true);
        await Run(false);
        Check(string.Join(",", Log), "long,after,after");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
