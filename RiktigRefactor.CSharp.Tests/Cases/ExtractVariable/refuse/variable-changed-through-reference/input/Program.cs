using System;

class Program
{
    static void Main()
    {
        var size = 1;
        ref var other = ref size;
        Check(/*[*/size + 1/*]*/, 2);
        other = 5;
        Check(size + 1, 6);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
