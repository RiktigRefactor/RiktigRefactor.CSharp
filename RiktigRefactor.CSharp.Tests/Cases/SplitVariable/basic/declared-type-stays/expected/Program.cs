using System;

class Program
{
    static string Name(long number) => "long";

    static string Name(int number) => "int";

    static void Main()
    {
        var number = 1L;
        long second = 2;
        Check(Name(second), "long");
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
