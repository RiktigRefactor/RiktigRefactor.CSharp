using System.Collections;
using System.Collections.Generic;

class Bag
{
    public IEnumerator<int> GetEnumerator(int /*|*/start)
    {
        yield return start;
    }

    public IEnumerator<int> GetEnumerator() => GetEnumerator(7);
}

class Program
{
    static void Main()
    {
        var total = 0;
        foreach (var item in new Bag())
        {
            total += item;
        }
        Check(total, 7);
    }

    static void Check<T>(T actual, T expected)
    {
        if (!Equals(actual, expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
