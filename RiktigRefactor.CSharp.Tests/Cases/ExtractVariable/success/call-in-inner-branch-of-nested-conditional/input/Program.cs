using System;

class Order
{
    public int Total { get; set; }
}

class Program
{
    static int Charge(Order order, bool isMember)
    {
        return /*[*/order.Total/*]*/ < 50 ? (isMember ? order.Total : AddFee(order)) : order.Total;
    }

    static int AddFee(Order order)
    {
        order.Total += 10;
        return order.Total;
    }

    static void Main()
    {
        Check(Charge(new Order { Total = 20 }, false), 30);
        Check(Charge(new Order { Total = 20 }, true), 20);
        Check(Charge(new Order { Total = 70 }, false), 70);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
