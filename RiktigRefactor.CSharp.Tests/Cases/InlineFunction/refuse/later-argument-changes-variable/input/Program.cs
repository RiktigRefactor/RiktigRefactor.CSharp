using System;

class Program
{
    static int Pair(int first, int second)
    {
        return first * 10 + second;
    }

    static int Run()
    {
        var first = 1;
        return /*|*/Pair(first, first = 5);
    }

    static void Main()
    {
        Check(Run(), 15);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
