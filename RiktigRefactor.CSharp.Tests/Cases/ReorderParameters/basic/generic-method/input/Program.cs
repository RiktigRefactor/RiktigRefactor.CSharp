using System;

class Program
{
    static string /*|*/Pair<TFirst, TSecond>(TFirst first, TSecond second) => $"{typeof(TFirst).Name} {first}, {typeof(TSecond).Name} {second}";

    static void Main()
    {
        Check(Pair(1, "a"), "Int32 1, String a");
        Check(Pair<long, object>(2, "b"), "Int64 2, Object b");
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
