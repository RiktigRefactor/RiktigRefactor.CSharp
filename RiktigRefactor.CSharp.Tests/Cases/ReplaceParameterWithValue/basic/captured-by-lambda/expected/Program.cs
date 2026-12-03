using System;

class Program
{
    static Func<int> Counter()
    {
        int start = 5;
        return () => start++;
    }

    static void Main()
    {
        var next = Counter();
        next();
        Check(next(), 6);
        var other = Counter();
        Check(other(), 5);
    }

    static void Check<T>(T actual, T expected)
    {
        if (!Equals(actual, expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
