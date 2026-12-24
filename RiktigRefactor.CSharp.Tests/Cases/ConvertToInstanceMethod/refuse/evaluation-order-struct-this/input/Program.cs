using System;

class Order(int quantity)
{
    public int Quantity => quantity;
}

struct Counter
{
    int count;

    int Next() => ++count;

    public override string ToString() => count.ToString();

    public string Describe() => Program.Describe(this, new Order(Next()));
}

class Program
{
    public static string /*|*/Describe(object value, Order order) => $"{value} {order.Quantity}";

    static void Main() => Check(new Counter().Describe(), "0 1");

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
