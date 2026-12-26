using System;

class Program
{
    class Order
    {
        public int Total { get; set; }
    }

    static int Fee(Order order, int[] rates)
    {
        var extracted = order.Total * 2;
        if (extracted > 100)
        {
            order.Total = 0;
            Console.Write("large");
            return -1;
        }

        var fee = 0;
        switch (rates.Length)
        {
            case 0:
                return 0;
            case 2:
                fee = 1 - 1;
                break;
        }

        foreach (var rate in rates)
        {
            fee += extracted + rate;
        }

        return fee;
    }

    static void Main() => Check(Fee(new Order { Total = 3 }, new[] { 1, 2 }), 15);

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
