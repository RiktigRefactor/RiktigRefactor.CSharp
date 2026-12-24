using System;

class Program
{
    static string /*|*/Show(byte left, long right) => $"first {left} {right}";

    static string Show(long left, int right) => $"second {left} {right}";

    static void Main()
    {
        Check(Show(1, 2L), "first 1 2");
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
