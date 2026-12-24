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
    static string Run()
    {
        var result = "";
        if (new Source() is (var points, var alias))
        {
            /*|*/if (points == 1)
            {
                result += "A";
                alias[0] = 2;
            }
            if (points == 2)
            {
                result += "B";
            }
        }

        return result;
    }

    static void Main() => Check(Run(), "AB");

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
