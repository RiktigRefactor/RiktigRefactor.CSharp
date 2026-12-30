using System;

class Order
{
    public int Total { get; set; }
}

class Program
{
    static int Charge(Order order)
    {
        var extracted = order.Total;
        var isSmall = extracted < 50;
        return isSmall ? Add(order, extracted) : Add(order, extracted + 1);
    }

    static int Add(Order order, int amount)
    {
        order.Total += amount;
        return order.Total;
    }

    static void Main()
    {
        Check(Charge(new Order { Total = 20 }), 40);
        Check(Charge(new Order { Total = 70 }), 141);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
