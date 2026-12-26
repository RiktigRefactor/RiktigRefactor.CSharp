using System;

class Program
{
    static readonly int Limit = Read();

    static int Read() => 5;

    static void Main()
    {
        var extracted = Limit + 1;
        var first = extracted;
        Read();
        Check(first + Limit + 1, 12);
        Check(extracted, 6);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
