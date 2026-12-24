using System;

class Order
{
    public string Status = "open";
    public override string ToString() => $"Order({Status})";
}

static class Program
{
    static void Expect(string expected, string actual)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected}, but got {actual}.");
        }
    }

    static string Ship(Order order)
    {
        order.Status = "shipped";
        return " -> tracking 42";
    }

    static void Main()
    {
        var order = new Order();
        var /*|*/tracking = Ship(order);
        string line = order + tracking;
        Expect("Order(shipped) -> tracking 42", line);
    }
}
