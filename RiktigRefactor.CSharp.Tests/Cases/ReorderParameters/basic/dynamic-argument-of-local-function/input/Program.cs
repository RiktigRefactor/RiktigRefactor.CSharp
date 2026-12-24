using System;

class Program
{
    static void Main()
    {
        dynamic one = 1;
        Check(Pair(one, 2), "1 2");
        static string /*|*/Pair(int left, int right) => $"{left} {right}";
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
