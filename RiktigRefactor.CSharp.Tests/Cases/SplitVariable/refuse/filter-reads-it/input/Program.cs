using System;

class Program
{
    static void Main()
    {
        var number = 1;
        var seen = 0;
        try
        {
            try
            {
                /*|*/number = 2;
                throw new InvalidOperationException();
            }
            finally
            {
                number = 3;
            }
        }
        catch (InvalidOperationException) when ((seen = number) > 0)
        {
        }

        Check(seen, 2);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
