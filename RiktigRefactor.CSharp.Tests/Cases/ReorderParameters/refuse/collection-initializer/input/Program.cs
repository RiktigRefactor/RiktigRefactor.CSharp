using System;
using System.Collections.Generic;

class Table : List<string>
{
    public void /*|*/Add(int number, int text) => Add($"{number}-{text}");
}

class Program
{
    static void Main()
    {
        Check(string.Join(" ", new Table { { 1, 2 } }), "1-2");
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
