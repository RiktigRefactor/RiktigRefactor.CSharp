using System;
using System.Collections.Generic;

static class Program
{
    static void Expect(string expected, string actual)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected}, but got {actual}.");
        }
    }

    static readonly Queue<int> Input = new(new[] { 2, 3 });

    static int ReadNumber() => Input.Dequeue();

    static void Main()
    {
        // The header of the data says: rows, then columns.
        var grid = new int[ReadNumber(), /*[*/ReadNumber()/*]*/];
        Expect("2 rows, 3 columns", $"{grid.GetLength(0)} rows, {grid.GetLength(1)} columns");
    }
}
