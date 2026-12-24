using System;

class Program
{
    static int Run(int number)
    {
        ref var alias = ref (number);
        var /*|*/copy = number;
        alias = 2;
        return copy;
    }

    static void Main() => Check(Run(1).ToString(), "1");

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
