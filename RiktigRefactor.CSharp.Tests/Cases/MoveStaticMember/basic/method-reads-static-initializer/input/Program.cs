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

    public static int /*|*/Price(int quantity) => quantity == 0 ? 0 : quantity * Rate;
}

class Pricing
{
    public static int Discount = Trace.Add("Pricing initialized");
}

class Program
{
    static void Main()
    {
        Trace.Add("price " + Order.Price(0));
        Trace.Add("price " + Order.Price(3));
        _ = Pricing.Discount;
        var trace = string.Join(", ", Trace.Lines);
        if (trace != "price 0, Order initialized, price 6, Pricing initialized")
        {
            throw new System.Exception(trace);
        }
    }
}
