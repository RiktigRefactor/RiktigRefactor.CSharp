using System;

class Program
{
    static string /*|*/Quote(string sku, int price, int qty) => $"{sku} {price} {qty}";

    static void Main()
    {
        var sku = "pen";
        var price = 5;
        Check(Quote(sku, price, 3), "pen 5 3");
        Check(Quote("ink", 2, 7), "ink 2 7");
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
