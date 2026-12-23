using System;

class Program
{
    static int total;

    static void Add(int amount)
    {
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
        Add(5);
        Add(-3);
        if (total != 5)
        {
            throw new Exception($"The total should be 5, but is {total}.");
        }
    }
}
