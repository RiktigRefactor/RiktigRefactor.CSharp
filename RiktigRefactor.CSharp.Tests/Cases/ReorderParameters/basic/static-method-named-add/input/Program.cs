using System;

class Program
{
    static string /*|*/Add(int left, int right) => $"{left}+{right}";

    static void Main()
    {
        Check(Add(1, 2), "1+2");
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
