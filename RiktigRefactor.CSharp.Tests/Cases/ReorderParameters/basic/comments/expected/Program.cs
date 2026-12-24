using System;

class Program
{
    static string Quote(
        string sku, // what is sold
        int qty,
        int price // for one
        ) // how many
        => $"{sku} {price} {qty}";

    static string Other(string sku) => Quote(
        sku, // the same
        2, // two
        1 /* one */
        );

    static void Main()
    {
        Check(Quote("a", 2 /* qty */, /* price */ 1), "a 1 2");
        Check(Quote("b", 4,
            3 // three
            ), "b 3 4");
        Check(Quote(
            "c",
            // This is the number.
            6,
            // This is the price.
            5), "c 5 6");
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
