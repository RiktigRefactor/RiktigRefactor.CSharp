using System;
using System.Diagnostics.CodeAnalysis;

class Source
{
    public void Deconstruct([UnscopedRef] out int number, out Span<int> alias)
    {
        number = 1;
        alias = new Span<int>(ref number);
    }
}

class Program
{
    static int Run()
    {
        if (new Source() is (var number, var alias))
        {
            var /*|*/copy = number;
            alias[0] = 2;
            return copy;
        }

        return 0;
    }

    static void Main() => Check(Run().ToString(), "1");

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
