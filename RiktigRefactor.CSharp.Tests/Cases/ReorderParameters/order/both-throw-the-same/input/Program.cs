using System;

class Program
{
    static int /*|*/Minus(int left, int right) => left - right;

    static void Main()
    {
        string? left = null, right = "abc";
        try
        {
            Check(Minus(left!.Length, right.Length), 0);
        }
        catch (NullReferenceException)
        {
            left = "a";
        }

        Check(Minus(left!.Length, right.Length), -2);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
