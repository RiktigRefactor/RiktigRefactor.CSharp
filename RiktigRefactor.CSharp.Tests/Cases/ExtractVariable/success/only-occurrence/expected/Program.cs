using System;

class Program
{
    static void Main()
    {
        var number = 1;
        var extracted = number + 1;
        Check(extracted * 2, 4);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
