using System;
using System.Threading.Tasks;

class Program
{
    static int index = 0;

    static string /*|*/Pair(ref int left, int right) => $"{left} {right}";

    static async Task<int> Change()
    {
        await Task.Yield();
        return index = 1;
    }

    static async Task Main()
    {
        int[] items = [5, 6];
        Check(Pair(ref items[index], await Change()), "5 1");
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
