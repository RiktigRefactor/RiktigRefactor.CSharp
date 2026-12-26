using System;

class Program
{
    [System.Diagnostics.Conditional("NEVER_DEFINED")]
    static void Trace(int value) => throw new Exception(value.ToString());

    static void Main()
    {
        var number = 1;
        /*|*/number = 2;
        Trace(number = 5);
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
