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
    static int Rate = Trace.Add("Order initialized");

    public static int /*|*/Minimum = 5;
}

class Pricing
{
}

class Program
{
    static void Main()
    {
        Trace.Add("minimum " + Order.Minimum);
        var trace = string.Join(", ", Trace.Lines);
        if (trace != "Order initialized, minimum 5")
        {
            throw new System.Exception(trace);
        }
    }
}
