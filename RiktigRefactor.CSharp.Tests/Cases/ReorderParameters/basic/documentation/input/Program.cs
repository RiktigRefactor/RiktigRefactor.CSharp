using System;

class Program
{
    /// <summary>The price of an order.</summary>
    /// <param name="price">For one.</param>
    static string /*|*/Quote(string sku, decimal price, int qty) => $"{sku} {price} {qty}";

    /// <summary>Not <see cref="Quote(string, decimal, int)"/> but <see cref="Quote(string)"/>, as <see cref="Program.Quote(string,decimal,int)"/> says.</summary>
    static string Quote(string sku) => Quote(sku, 1m, 2);

    static void Main()
    {
        Check(Quote("a"), "a 1 2");
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
