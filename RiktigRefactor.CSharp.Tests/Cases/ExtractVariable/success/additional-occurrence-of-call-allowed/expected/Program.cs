using System;

class Program
{
    static int Read() => 5;

    static void Main()
    {
        var extracted = Read();
        Check(extracted, 5);
        Check(extracted, 5);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
