using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

class Program
{
    static readonly AsyncLocal<int> depth = new AsyncLocal<int>();

    static void Change() => depth.Value = 7;

    static int Double(int value) => value * 2;

    static async Task<int> Run()
    {
        Change();
        await Extracted();
        return depth.Value;
    }

    private static async Task Extracted()
    {
        Console.Write($"{Double(2)} {depth.Value}");
        await Task.Yield();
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
