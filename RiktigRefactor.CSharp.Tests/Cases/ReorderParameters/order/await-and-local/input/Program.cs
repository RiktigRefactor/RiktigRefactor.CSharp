using System;
using System.Threading.Tasks;

class Program
{
    static string /*|*/Pair(int left, int right) => $"{left} {right}";

    static async Task Main()
    {
        var local = 1;
        Check(Pair(local, await Task.FromResult(2)), "1 2");
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
