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

    public static int /*|*/Twice(int value) => value * 2;
}

class Pricing
{
    public static int Discount = Trace.Add("Pricing initialized");

    public static int /*keep:|*/Double(int value) => value * 2;
}

class Program
{
    static void Main()
    {
        Trace.Add("twice " + Order.Twice(21));
        _ = Order.Rate;
        _ = Pricing.Discount;
        var trace = string.Join(", ", Trace.Lines);
        if (trace != "twice 42, Order initialized, Pricing initialized")
        {
            throw new System.Exception(trace);
        }
    }
}
