using System;
using System.Collections.Generic;
using System.Threading.Tasks;

class Program
{
    static readonly List<string> Log = [];

    static async Task<bool> NoteLater(string name, bool value)
    {
        await Task.Yield();
        return Note(name, value);
    }

    static async Task Run(bool a, bool b)
    {
        if (Note("a", a))
        {
            if (await NoteLater("b", b))
            {
                Log.Add("body");
            }
        }
    }

    static bool Note(string name, bool value)
    {
        Log.Add(name);
        return value;
    }

    static async Task Main()
    {
        await Run(true, true);
        await Run(false, true);
        await Run(true, false);
        Check(string.Join(",", Log), "a,b,body,a,a,b");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
