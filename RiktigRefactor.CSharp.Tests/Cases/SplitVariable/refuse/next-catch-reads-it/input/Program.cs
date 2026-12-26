using System;

class Program
{
    static void Main()
    {
        var number = 1;
        /*|*/number = 2;
        try
        {
            throw new InvalidOperationException();
        }
        catch (InvalidOperationException) when ((number = 5) > 100)
        {
        }
        catch (Exception)
        {
            Check(number, 5);
        }
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
