using System;

class Program
{
    static int Run(bool isOpen)
    {
        try
        {
            var points = 1;
            if (!isOpen)
                throw new InvalidOperationException($"{points}");
            points++;

            throw new InvalidOperationException($"{points}");
        }
        catch (InvalidOperationException exception)
        {
            return int.Parse(exception.Message);
        }
    }

    static void Main()
    {
        Check(Run(true), 2);
        Check(Run(false), 1);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
