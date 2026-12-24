using System;

class Program
{
    static void Main()
    {
        dynamic one = 1;
        Check(Pair(2, one), "1 2");
        static string Pair(int right, int left) => $"{left} {right}";
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
