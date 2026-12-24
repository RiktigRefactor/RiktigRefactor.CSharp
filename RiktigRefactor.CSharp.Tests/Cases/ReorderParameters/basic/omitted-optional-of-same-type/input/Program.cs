using System;

class Program
{
    static string /*|*/Box(string item, int width = 1, int height = 2) => $"{item} {width} {height}";

    static void Main()
    {
        Check(Box("a", 5), "a 5 2");
        Check(Box("b", height: 7), "b 1 7");
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
