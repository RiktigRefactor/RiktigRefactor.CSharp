using System;

class Program
{
    static int Run(int number)
    {
        var /*|*/copy = number;
        (copy)++;
        return number;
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
