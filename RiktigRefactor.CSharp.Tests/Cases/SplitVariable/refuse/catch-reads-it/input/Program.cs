using System;

class Program
{
    static void Fail() => throw new InvalidOperationException();

    static void Main()
    {
        var number = 1;
        try
        {
            /*|*/number = 2;
            Fail();
            number = 3;
        }
        catch (InvalidOperationException)
        {
        }

        Check(number, 2);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
