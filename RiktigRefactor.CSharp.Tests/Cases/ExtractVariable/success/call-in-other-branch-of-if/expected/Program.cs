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
        if (extracted < 50)
        {
            return AddFee(order);
        }
        else if (extracted < 100)
        {
            AddFee(order);
        }
        else
        {
            Check(extracted, 200);
        }

        return 1;
    }

    static int AddFee(Order order)
    {
        order.Total += 10;
        return order.Total;
    }

    static void Main()
    {
        Check(Charge(new Order { Total = 20 }), 30);
        Check(Charge(new Order { Total = 70 }), 1);
        Check(Charge(new Order { Total = 200 }), 1);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
