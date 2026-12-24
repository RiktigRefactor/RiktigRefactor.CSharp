using System;

class Program
{
    static string /*|*/Quote(int price, long qty) => $"new {price} {qty}";

    static string Quote(string text) => "text " + text;

    static void Main()
    {
        Check(Quote(1, 2L), "new 1 2");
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
