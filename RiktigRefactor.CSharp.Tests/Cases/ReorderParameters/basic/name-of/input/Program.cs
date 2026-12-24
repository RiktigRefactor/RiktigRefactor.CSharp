using System;

class Program
{
    static string /*|*/Quote(int price, int qty) => $"{nameof(Quote)} {price} {qty}";

    static void Main()
    {
        Check(nameof(Quote) + Quote(1, 2), "QuoteQuote 1 2");
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
