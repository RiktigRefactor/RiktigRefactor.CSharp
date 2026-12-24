using System;

class Program
{
    static string /*|*/Join(string name, params int[] values) => name + values.Length;

    static void Main()
    {
        Check(Join("a", 1, 2), "a2");
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
