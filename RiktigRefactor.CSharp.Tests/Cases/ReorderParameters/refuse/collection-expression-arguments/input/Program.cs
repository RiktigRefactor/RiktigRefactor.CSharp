using System;
using System.Collections.Generic;

class Range : List<int>
{
    public /*|*/Range(int start, int end) => Text = $"{start}-{end}";

    public string Text { get; }
}

class Program
{
    static void Main()
    {
        Range range = [with(1, 2), 3];
        Check(range.Text, "1-2");
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
