using System.Collections.Generic;

static class Trace
{
    public static readonly List<string> Lines = new List<string>();

    public static int Add(string line)
    {
        Lines.Add(line);
        return 2;
    }
}

class Order
{
    public static int Rate = Trace.Add("Order initialized");

    public static event System.Action /*|*/Placed
    {
        add => Trace.Add("subscribed");
        remove => Trace.Add("unsubscribed");
    }
}

class Pricing
{
    public static int Discount = Trace.Add("Pricing initialized");
}

class Program
{
    static void Main()
    {
        Order.Placed += () => { };
        _ = Order.Rate;
        _ = Pricing.Discount;
        var trace = string.Join(", ", Trace.Lines);
        if (trace != "subscribed, Order initialized, Pricing initialized")
        {
            throw new System.Exception(trace);
        }
    }
}
