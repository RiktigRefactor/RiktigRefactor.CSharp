using System;

class Program
{
    /// <summary>The price of an order.</summary>
    /// <param name="price">For one.</param>
    static string Quote(string sku, int qty, decimal price) => $"{sku} {price} {qty}";

    /// <summary>Not <see cref="Quote(string, int, decimal)"/> but <see cref="Quote(string)"/>, as <see cref="Program.Quote(string,int,decimal)"/> says.</summary>
    static string Quote(string sku) => Quote(sku, 2, 1m);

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
