using System;

class Program
{
    static void Main()
    {
        var size = 3;
        Check((size == 2 && size * 2 == 4) || /*[*/size * 2/*]*/ == 6, true);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
