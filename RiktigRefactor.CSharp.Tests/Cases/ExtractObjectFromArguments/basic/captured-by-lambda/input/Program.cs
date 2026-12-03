using System;

class Program
{
    static Func<int> /*|*/MakeAdder(int x, int y)
    {
        return () => x + y;
    }

    static void Main()
    {
        var adder = MakeAdder(3, 4);
        Check(adder(), 7);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
