using System;

class Order
{
    public int Total { get; set; }
}

class Program
{
    static int Charge(Order order)
    {
        return /*[*/order.Total/*]*/ < 50 ? AddFee(order) : order.Total;
    }

    static int AddFee(Order order)
    {
        order.Total += 10;
        return order.Total;
    }

    static void Main()
    {
        Check(Charge(new Order { Total = 20 }), 30);
        Check(Charge(new Order { Total = 70 }), 70);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
