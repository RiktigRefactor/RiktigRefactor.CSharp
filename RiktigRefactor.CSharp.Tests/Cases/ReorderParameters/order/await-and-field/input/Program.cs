using System;
using System.Threading.Tasks;

class Program
{
    static int count = 1;

    static string /*|*/Pair(int left, int right) => $"{left} {right}";

    static async Task<int> Change()
    {
        await Task.Yield();
        return count = 7;
    }

    static async Task Main()
    {
        Check(Pair(count, await Change()), "1 7");
        Check(Pair(await Change(), count), "7 7");
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
