using System;

class Order
{
    public int Total { get; set; }
}

class Program
{
    static int Charge(Order order)
    {
        var sum = /*[*/order.Total/*]*/;
        for (var month = 0; month < 2; month++)
        {
            sum += month == 0
                ? AddFee(order)
                : order.Total;
        }

        return sum;
    }

    static int AddFee(Order order)
    {
        order.Total += 10;
        return order.Total;
    }

    static void Main() => Check(Charge(new Order { Total = 20 }), 80);

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
