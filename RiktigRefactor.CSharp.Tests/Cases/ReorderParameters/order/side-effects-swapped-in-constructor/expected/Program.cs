using System;
using System.Collections.Generic;

class Line
{
    public Line(int qty, int price) => Text = $"{price} {qty}";

    public string Text { get; }
}

class Order : Line
{
    public Order()
        : base(price: Program.Next("a"), qty: Program.Next("b"))
    {
    }
}

class Program
{
    static readonly List<string> Trace = [];

    public static int Next(string name) => Log(name, Trace.Count + 1);

    static void Main()
    {
        Check(new Line(price: Next("price"), qty: Next("qty")).Text, "1 2");
        CheckTrace("price,qty");
        Check(new Order().Text, "1 2");
        CheckTrace("a,b");
    }

    static T Log<T>(string name, T value)
    {
        Trace.Add(name);
        return value;
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }

    static void CheckTrace(string expected)
    {
        var actual = string.Join(",", Trace);
        Trace.Clear();
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
