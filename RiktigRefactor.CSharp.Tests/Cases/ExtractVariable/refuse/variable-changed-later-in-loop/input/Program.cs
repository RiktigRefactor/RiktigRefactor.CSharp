using System;

class Program
{
    static void Main()
    {
        var size = 1;
        Check(/*[*/size + 1/*]*/, 2);
        var sum = 0;
        for (var index = 0; index < 2; index++)
        {
            sum += size + 1;
            size++;
        }

        Check(sum, 5);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
