using System;
using System.Collections.Generic;
using System.Threading.Tasks;

class Program
{
    static async IAsyncEnumerable<int> Numbers()
    {
        yield return 1;
        yield return 2;
        await Task.CompletedTask;
    }

    static async Task Main()
    {
        var total = 0;
        /*|*/await foreach (var number in Numbers())
        {
            total += number;
        }

        if (total != 3)
        {
            throw new Exception($"Expected 3.");
        }
    }
}
