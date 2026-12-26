using System;

class Program
{
    static int Run(string text)
    {
        var step = 1;
        try
        {
            /*[*/step = 2;
            return int.Parse(text);/*]*/
        }
        catch (FormatException)
        {
        }

        return -step;
    }

    static void Main()
    {
        Check(Run("5"), 5);
        Check(Run("x"), -2);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
