using System;

class Program
{
    static string Pair<TFirst, TSecond>(TSecond second, TFirst first) => $"{typeof(TFirst).Name} {first}, {typeof(TSecond).Name} {second}";

    static void Main()
    {
        Check(Pair("a", 1), "Int32 1, String a");
        Check(Pair<long, object>("b", 2), "Int64 2, Object b");
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
