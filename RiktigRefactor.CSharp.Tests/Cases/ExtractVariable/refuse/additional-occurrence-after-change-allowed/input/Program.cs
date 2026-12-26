using System;

class Program
{
    static void Main()
    {
        var size = 1;
        Check(/*[*/size + 1/*]*/, 2);
        size = 2;
        Check(/*additionalOccurrences:[*/size + 1/*additionalOccurrences:]*/, 3);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
