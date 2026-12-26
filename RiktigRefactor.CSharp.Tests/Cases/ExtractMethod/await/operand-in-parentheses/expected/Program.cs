using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

class Program
{
    static async Task<string> Load(int id)
    {
        await Task.Yield();
        return new string('x', id);
    }

    static string Twice(string text) => text + text;

    static async Task<int> Run(int id)
    {
        return (await Extracted(id)).Length;
    }

    private static async Task<string> Extracted(int id) => Twice(await Load(id));

    static void Main()
    {
        Check(Run(2).GetAwaiter().GetResult(), 4);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
