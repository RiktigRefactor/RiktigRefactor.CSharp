using System;
using System.Collections.Generic;

class Program
{
    static readonly List<string> Trace = [];

    static string /*|*/Quote(string sku, int price, int qty) => $"{sku} {price} {qty}";

    static void Main()
    {
        Check(Quote(Log("sku", "a"), Log("price", 1), Log("qty", 2)), "a 1 2");
        CheckTrace("sku,price,qty");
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
