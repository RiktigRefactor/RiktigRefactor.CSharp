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

    public static int /*|*/Minimum => 5;
}

class Pricing
{
    public static int Discount = Trace.Add("Pricing initialized");
}

class Program
{
    static void Main()
    {
        Trace.Add("minimum " + Order.Minimum);
        _ = Order.Rate;
        _ = Pricing.Discount;
        var trace = string.Join(", ", Trace.Lines);
        if (trace != "minimum 5, Order initialized, Pricing initialized")
        {
            throw new System.Exception(trace);
        }
    }
}
