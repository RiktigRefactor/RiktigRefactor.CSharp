using System;

class Program
{
    static int Apply(int seed) => ((Func<int, int>)(x => x + seed))(1);

    static void Main()
    {
        var result = /*|*/Apply(2);
        Check(result, 3);
    }

    static void Check(int actual, int expected)
    {
        if (actual != expected)
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
