using System;
using System.Threading.Tasks;

class Program
{
    static async Task<int> RunAsync(bool isOpen)
    {
        var points = 2;
        if (!isOpen)
            return await Task.FromResult(points);
        points = 7;

        return await Task.FromResult(points);
    }

    static void Main()
    {
        Check(RunAsync(true).Result + RunAsync(false).Result, 9);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
