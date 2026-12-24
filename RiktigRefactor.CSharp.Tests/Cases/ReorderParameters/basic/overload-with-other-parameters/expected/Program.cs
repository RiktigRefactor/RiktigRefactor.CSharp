using System;

class Program
{
    static string Quote(long qty, int price) => $"new {price} {qty}";

    static string Quote(string text) => "text " + text;

    static void Main()
    {
        Check(Quote(2L, 1), "new 1 2");
        Check(Quote("a"), "text a");
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
