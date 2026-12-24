using System;

class Order(int quantity)
{
    public int Quantity => quantity;
}

static class Counting
{
    public static int Next(this ref int value) => ++value;
}

class Program
{
    public static string /*|*/Describe(object value, Order order) => $"{value} {order.Quantity}";

    static void Main()
    {
        var count = 1;
        Check(Describe(count, new Order(count.Next())), "1 2");
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
