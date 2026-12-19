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

    public static int Twice(int value) => value * 2;
}

class Program
{
    static void Main()
    {
        int value = 21;
        var twice = value * 2;
        Trace.Add("twice " + twice);
        _ = Order.Rate;
        var trace = string.Join(", ", Trace.Lines);
        if (trace != "twice 42, Order initialized")
        {
            throw new System.Exception(trace);
        }
    }
}
