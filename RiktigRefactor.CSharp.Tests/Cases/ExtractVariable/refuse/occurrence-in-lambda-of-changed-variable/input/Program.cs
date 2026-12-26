using System;

class Program
{
    static void Main()
    {
        var size = 1;
        Check(/*[*/size + 1/*]*/, 2);
        Func<int> later = () => size + 1;
        size = 5;
        Check(later(), 6);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
