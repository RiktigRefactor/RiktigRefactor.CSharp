using System;

class Program
{
    static void Main()
    {
        var size = 2;
        Check(/*[*/size + 1/*]*/, 3);
        if (size > 1)
        {
            Check(/*additionalOccurrences:[*/size + 1/*additionalOccurrences:]*/, 3);
        }

        Check(size + 1, 3);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
