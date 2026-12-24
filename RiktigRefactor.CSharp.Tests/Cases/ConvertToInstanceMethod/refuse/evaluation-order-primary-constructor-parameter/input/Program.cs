using System;

class Order(int quantity)
{
    public int Quantity => quantity;
}

class Counter(int count)
{
    int Next() => ++count;

    public string Describe() => Program.Describe(count, new Order(Next()));
}

class Program
{
    public static string /*|*/Describe(object value, Order order) => $"{value} {order.Quantity}";

    static void Main() => Check(new Counter(1).Describe(), "1 2");

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
