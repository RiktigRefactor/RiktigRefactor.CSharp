using System;

class Program
{
    class Order
    {
        public int Total { get; set; }
    }

    static void Main()
    {
        var order = new Order();
        var same = order;
        var before = /*[*/order.Total + 1/*]*/;
        same.Total = 4;
        Check(order.Total + 1, 5);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
