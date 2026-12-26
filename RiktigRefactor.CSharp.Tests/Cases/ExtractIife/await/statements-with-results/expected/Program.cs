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
        (count, int first) = await ((Func<int, int, Task<(int, int)>>)(static async (id, count) =>
        {
            var first = await Load(id);
            count += await Load(first);
            return (count, first);
        }))(id, count);
        return first + count;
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
