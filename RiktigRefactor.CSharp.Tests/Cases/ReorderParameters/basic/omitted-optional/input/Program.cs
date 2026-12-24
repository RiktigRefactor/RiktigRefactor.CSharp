using System;

class Program
{
    static string /*|*/Pack(string item, int count = 1, string note = "-") => $"{item} {count} {note}";

    static void Main()
    {
        Check(Pack("a"), "a 1 -");
        Check(Pack("b", 2), "b 2 -");
        Check(Pack("c", 3, "fragile"), "c 3 fragile");
        Check(Pack("d", note: "heavy"), "d 1 heavy");
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
