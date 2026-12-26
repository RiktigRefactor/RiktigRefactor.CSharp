using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

class Program
{
    static async Task<int> Load(int id)
    {
        await Task.Yield();
        return id * 10;
    }

    static async Task<int> Run(int id)
    {
        var count = 1;
        (count, int first) = await Extracted(id, count);
        return first + count;
    }

    private static async Task<(int, int)> Extracted(int id, int count)
    {
        var first = await Load(id);
        count += await Load(first);
        return (count, first);
    }

    static void Main()
    {
        Check(Run(2).GetAwaiter().GetResult(), 221);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
