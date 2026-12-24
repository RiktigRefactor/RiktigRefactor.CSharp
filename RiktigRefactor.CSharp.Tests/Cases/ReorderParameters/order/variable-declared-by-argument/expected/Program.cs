using System;

class Program
{
    static string Pair(int right, int left) => $"{left} {right}";

    static int Read(out int value) => (value = 5) + 1;

    static void Main()
    {
        Check(Pair(left: Read(out var n), right: n), "6 5");
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
