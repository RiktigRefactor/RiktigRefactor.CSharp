using System;

class Program
{
    static string /*|*/Quote(string sku, int price, int qty) => $"{sku} {price} {qty}";

    static void Main()
    {
        Check(Quote("a", 1, 2), "a 1 2");
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
