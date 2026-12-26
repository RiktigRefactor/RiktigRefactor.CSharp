using System;

class Program
{
    static int Read() => 5;

    static void Main()
    {
        Check(/*[*/Read()/*]*/, 5);
        Check(/*additionalOccurrences:[*/Read()/*additionalOccurrences:]*/, 5);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
