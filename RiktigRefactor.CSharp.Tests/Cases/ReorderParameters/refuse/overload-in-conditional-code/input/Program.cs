using System;

class Program
{
    static string /*|*/Pair(long left, long right) => $"long {left} {right}";

#if !NEVER
    static string Pair(int left, int right) => $"int {left} {right}";
#endif

    static void Main()
    {
        Check(Pair(1L, 2L), "long 1 2");
        Check(Pair(1, 2), "int 1 2");
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
