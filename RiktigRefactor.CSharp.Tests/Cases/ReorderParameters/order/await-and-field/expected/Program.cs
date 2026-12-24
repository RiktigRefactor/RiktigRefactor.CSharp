using System;
using System.Threading.Tasks;

class Program
{
    static int count = 1;

    static string Pair(int right, int left) => $"{left} {right}";

    static async Task<int> Change()
    {
        await Task.Yield();
        return count = 7;
    }

    static async Task Main()
    {
        Check(Pair(left: count, right: await Change()), "1 7");
        Check(Pair(left: await Change(), right: count), "7 7");
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
