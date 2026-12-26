using System;

class Program
{
    static string Describe(int size)
    {
        var text = nameof(size) + size;
        return text;
    }

    static string Run(int size)
    {
        return /*|*/Describe(size + 1);
    }

    static void Main()
    {
        Check(Run(1), "size2");
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
