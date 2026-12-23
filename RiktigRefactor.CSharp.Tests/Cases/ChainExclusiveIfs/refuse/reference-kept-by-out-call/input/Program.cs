using System;
using System.Diagnostics.CodeAnalysis;

class Program
{
    ref struct Keeper
    {
        public ref int Value;
    }

    static Keeper Keep([UnscopedRef] out int value)
    {
        value = 0;
        return new Keeper { Value = ref value };
    }

    static string Run()
    {
        var result = "";
        var keeper = Keep(out var points);
        /*|*/if (points == 0)
        {
            result += "A";
            keeper.Value = 1;
        }
        if (points == 1)
        {
            result += "B";
        }

        return result;
    }

    static void Main()
    {
        Check(Run(), "AB");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
