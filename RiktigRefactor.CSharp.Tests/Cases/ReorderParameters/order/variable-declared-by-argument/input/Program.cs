using System;

class Program
{
    static string /*|*/Pair(int left, int right) => $"{left} {right}";

    static int Read(out int value) => (value = 5) + 1;

    static void Main()
    {
        Check(Pair(Read(out var n), n), "6 5");
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
