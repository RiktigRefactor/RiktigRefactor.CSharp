using System;

class Program
{
    static void Main()
    {
        var size = 4;
        Func<int> later;
        Check(/*[*/size * 2/*]*/, 8);
        later = () => size * 2;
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
