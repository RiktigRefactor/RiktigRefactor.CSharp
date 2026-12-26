using System;

class Program
{
    class Order
    {
        public int Total { get; set; }

        public override string ToString() => (++Total).ToString();
    }

    static void Main()
    {
        var order = new Order();
        var before = /*[*/order.Total * 2/*]*/;
        var text = $"{order}";
        Check(order.Total * 2, 2);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
