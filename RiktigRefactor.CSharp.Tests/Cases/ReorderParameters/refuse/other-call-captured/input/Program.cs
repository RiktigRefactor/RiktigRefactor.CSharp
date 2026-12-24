using System;

class Program
{
    static string /*|*/Show(string text, int count) => $"first {text} {count}";

    static string Show(object count, object text) => $"second {text} {count}";

    static void Main()
    {
        Check(Show("a", 1), "first a 1");
        Check(Show(1, "a"), "second a 1");
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
