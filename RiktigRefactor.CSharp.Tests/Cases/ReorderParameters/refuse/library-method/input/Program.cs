using System;

class Program
{
    static void Main()
    {
        Check("abcd"./*|*/Substring(1, 2), "bc");
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
