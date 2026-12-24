using System;

class Program
{
    static string /*|*/Pack(string item, int count = 1) => $"{item} {count}";

    static void Main()
    {
        Check(Pack("a"), "a 1");
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
