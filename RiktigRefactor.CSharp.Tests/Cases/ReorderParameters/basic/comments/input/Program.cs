using System;

class Program
{
    static string /*|*/Quote(
        string sku, // what is sold
        int price, // for one
        int qty) // how many
        => $"{sku} {price} {qty}";

    static string Other(string sku) => Quote(
        sku, // the same
        1, /* one */
        2 // two
        );

    static void Main()
    {
        Check(Quote("a", /* price */ 1, 2 /* qty */), "a 1 2");
        Check(Quote("b", 3, // three
            4), "b 3 4");
        Check(Quote(
            "c",
            // This is the price.
            5,
            // This is the number.
            6), "c 5 6");
        Check(Other("d"), "d 1 2");
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
