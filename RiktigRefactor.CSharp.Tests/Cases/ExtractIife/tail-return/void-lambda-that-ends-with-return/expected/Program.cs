using System;

class Program
{
    static int total;

    static void Main()
    {
        Action<int> add = amount =>
        {
            ((Action<int>)(static (amount) =>
            {
                if (amount > 0)
                {
                    total += amount;
                }

                return;
            }))(amount);
        };
        add(5);
        add(-3);
        if (total != 5)
        {
            throw new Exception($"The total should be 5, but is {total}.");
        }
    }
}
