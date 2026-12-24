using System;
using System.Collections.Generic;

class Program
{
    static readonly List<string> Trace = [];

    static string /*|*/Quote(string sku, int price, int qty) => $"{sku} {price} {qty}";

    static void Main()
    {
        Check(Quote("a", qty: Log("qty", 1), price: Log("price", 2)), "a 2 1");
        Check(Quote("b", price: Log("price", 3), qty: Log("qty", 4)), "b 3 4");
        Check(Quote(qty: Log("qty", 5), price: Log("price", 6), sku: Log("sku", "c")), "c 6 5");
        Check(Quote("d", 7, qty: 8), "d 7 8");
        Check(Quote(sku: "e", 9, 10), "e 9 10");
        CheckTrace("qty,price,price,qty,qty,price,sku");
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
