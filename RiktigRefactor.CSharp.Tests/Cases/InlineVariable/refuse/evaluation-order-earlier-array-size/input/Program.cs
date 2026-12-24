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
        // The header of the data says: columns, then rows.
        var /*|*/columns = ReadNumber();
        var grid = new int[ReadNumber(), columns];
        Expect("3 rows, 2 columns", $"{grid.GetLength(0)} rows, {grid.GetLength(1)} columns");
    }
}
