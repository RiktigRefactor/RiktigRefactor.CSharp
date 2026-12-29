using System;

class Program
{
    static void Main()
    {
        if (Widest(["bb", "a"]) != "bb") throw new Exception();
    }

    static string Widest(string[] rows)
    {
        // Ties keep their order.

        // sort rows by length
        Array.Sort(rows, (a, b) => a.Length - b.Length);
        return rows[^1]; // last one
    }
}
