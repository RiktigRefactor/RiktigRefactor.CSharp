using System;

class Order(int quantity)
{
    public int Quantity => quantity;
}

class Program
{
    public static string /*|*/Describe(object value, Order order) => $"{value} {order.Quantity}";

    static void Main()
    {
        var count = 1;
        ref var alias = ref count;
        Check(Describe(count, new Order(alias = 5)), "1 5");
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
