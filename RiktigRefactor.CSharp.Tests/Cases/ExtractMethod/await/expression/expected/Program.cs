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
        var total = 1 + await Extracted(id);
        return total;
    }

    private static async Task<int> Extracted(int id) => await Load(id) * 2;

    static void Main()
    {
        Check(Run(2).GetAwaiter().GetResult(), 41);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
