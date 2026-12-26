using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

class Program
{
    static string log = "";

    class Resource : IAsyncDisposable
    {
        public async ValueTask DisposeAsync()
        {
            await Task.Yield();
            log += "disposed ";
        }
    }

    static async IAsyncEnumerable<int> Numbers()
    {
        yield return 1;
        await Task.Yield();
        yield return 2;
    }

    static async Task<string> Run()
    {
        var sum = 0;
        sum = await ((Func<int, Task<int>>)(static async (sum) =>
        {
            await using (new Resource())
            {
                await foreach (var number in Numbers())
                {
                    sum += number;
                }
            }
            return sum;
        }))(sum);

        return log + sum;
    }

    static void Main()
    {
        Check(Run().GetAwaiter().GetResult(), "disposed 3");
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
