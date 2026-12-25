using System;

class Program
{
    static string Name() => "method";

    static void Main()
    {
        /*|*/if (true)
        {
            Check(Name(), "local");
            static string Name() => "local";
        }

        Check(Name(), "method");
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
