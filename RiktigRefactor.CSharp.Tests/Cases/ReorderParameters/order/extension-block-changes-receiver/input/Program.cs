using System;

static class Counting
{
    extension(ref int value)
    {
        public int Next() => ++value;

        public int Doubled => value *= 2;
    }
}

class Program
{
    static string /*|*/Pair(int left, int right) => $"{left} {right}";

    static void Main()
    {
        var called = 1;
        Check(Pair(called, called.Next()), "1 2");
        var read = 5;
        Check(Pair(read + 1, read.Doubled), "6 10");
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
