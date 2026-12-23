using System;
using System.Threading.Tasks;

class Program
{
    static int total;

    static async ValueTask AddAsync(int amount)
    {
        await Task.Yield();
        ((Action<int>)(static (amount) =>
        {
            if (amount < 0)
            {
                return;
            }

            total += amount;
        }))(amount);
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
