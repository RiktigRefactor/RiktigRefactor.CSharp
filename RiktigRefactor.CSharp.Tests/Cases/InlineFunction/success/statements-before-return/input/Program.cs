using System;

class Program
{
    static decimal Total(decimal price, int count)
    {
        // Large orders are cheaper.
        var discount = 0m;
        if (count > 10)
        {
            discount = 0.1m;
        }

        var sum = price * count;
        return sum - sum * discount;
    }

    static decimal Pay(decimal cost, int items)
    {
        var shipping = 5m;
        return /*|*/Total(cost + 1, items) + shipping;
    }

    static void Main()
    {
        Check(Pay(1m, 20), 41.0m);
        Check(Pay(1m, 2), 9m);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
