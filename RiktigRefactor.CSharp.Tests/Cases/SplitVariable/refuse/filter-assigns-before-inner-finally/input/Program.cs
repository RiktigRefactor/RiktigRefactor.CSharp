using System;

class Program
{
    static void Main()
    {
        var number = 1;
        var seen = 0;
        /*|*/number = 2;
        try
        {
            try
            {
                if (DateTime.Now.Year > 1)
                {
                    throw new InvalidOperationException();
                }
            }
            finally
            {
                seen = number;
            }
        }
        catch (InvalidOperationException) when ((number = 5) > 1)
        {
        }

        Check(seen, 5);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
