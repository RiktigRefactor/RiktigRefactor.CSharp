using System;

class Guard(Action report) : IDisposable
{
    public void Dispose() => report();
}

class Program
{
    static int reported;

    static int Add(int amount)
    {
        var total = 1;
        using var guard = new Guard(() => reported = total);
        /*[*/total += amount;
        if (amount > 10)
        {
            return 10;
        }

        return total;/*]*/
    }

    static void Main()
    {
        if (Add(4) != 5 || reported != 5)
        {
            throw new Exception($"The total reported should be 5, but is {reported}.");
        }
    }
}
