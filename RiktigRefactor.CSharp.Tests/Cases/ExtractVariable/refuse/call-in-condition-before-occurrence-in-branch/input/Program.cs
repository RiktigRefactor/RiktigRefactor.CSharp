using System;

class Order
{
    public int Total { get; set; }
}

class Program
{
    static int Charge(Order order)
    {
        var before = /*[*/order.Total/*]*/;
        return AddFee(order) > 50 ? before : order.Total;
    }

    static int AddFee(Order order)
    {
        order.Total += 10;
        return order.Total;
    }

    static void Main() => Check(Charge(new Order { Total = 20 }), 30);

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
