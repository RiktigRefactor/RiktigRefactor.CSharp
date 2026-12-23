using System;
using System.Threading.Tasks;

class Program
{
    static int total;

    static async ValueTask AddAsync(int amount)
    {
        await Task.Yield();
        Extracted(amount);
    }

    private static void Extracted(int amount)
    {
        if (amount < 0)
        {
            return;
        }

        total += amount;
    }

    static void Main()
    {
        AddAsync(5).AsTask().GetAwaiter().GetResult();
        AddAsync(-3).AsTask().GetAwaiter().GetResult();
        if (total != 5)
        {
            throw new Exception($"The total should be 5, but is {total}.");
        }
    }
}
