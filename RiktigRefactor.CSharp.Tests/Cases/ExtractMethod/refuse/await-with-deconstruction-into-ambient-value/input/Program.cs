using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

class Program
{
    static readonly AsyncLocal<int> depth = new AsyncLocal<int>();

    static async Task<int> Run()
    {
        var other = 0;
        /*[*/(depth.Value, other) = (7, 1);
        _ = other;
        await Task.Yield();/*]*/
        return depth.Value;
    }

    static void Main()
    {
        Check(Run().GetAwaiter().GetResult(), 7);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
