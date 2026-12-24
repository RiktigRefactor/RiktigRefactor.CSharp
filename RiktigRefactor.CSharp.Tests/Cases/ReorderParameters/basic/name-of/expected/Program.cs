using System;

class Program
{
    static string Quote(int qty, int price) => $"{nameof(Quote)} {price} {qty}";

    static void Main()
    {
        Check(nameof(Quote) + Quote(2, 1), "QuoteQuote 1 2");
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
