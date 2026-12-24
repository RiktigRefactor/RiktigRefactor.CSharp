using System;

class Program
{
    static int Minus(int right, int left) => left - right;

    static void Main()
    {
        string? left = null, right = "abc";
        try
        {
            Check(Minus(left: left!.Length, right: right.Length), 0);
        }
        catch (NullReferenceException)
        {
            left = "a";
        }

        Check(Minus(left: left!.Length, right: right.Length), -2);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
