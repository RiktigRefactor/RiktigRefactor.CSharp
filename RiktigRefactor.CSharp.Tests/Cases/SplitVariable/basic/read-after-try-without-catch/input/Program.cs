using System;

class Program
{
    static void Main()
    {
        var number = 1;
        try
        {
            /*|*/number = 2;
            Check(number, 2);
            number = 3;
        }
        finally
        {
            Console.Write("");
        }

        Check(number, 3);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
