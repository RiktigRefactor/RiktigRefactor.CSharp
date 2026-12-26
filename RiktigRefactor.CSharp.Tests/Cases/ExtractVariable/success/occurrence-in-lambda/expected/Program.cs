using System;

class Program
{
    static void Main()
    {
        var size = 4;
        Func<int> later;
        var extracted = size * 2;
        Check(extracted, 8);
        later = () => extracted;
        Check(later(), 8);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
