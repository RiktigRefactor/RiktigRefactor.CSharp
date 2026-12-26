using System;

class Program
{
    class Order
    {
        public int Total { get; set; }
    }

    static void Add(Order order) => order.Total++;

    static void Main()
    {
        var order = new Order();
        var before = /*[*/order.Total + 1/*]*/;
        Add(order);
        Check(order.Total + 1, 2);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
