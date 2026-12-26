using System;

class Program
{
    static void Main()
    {
        var extracted = 16;
        var text = new string('x', extracted);
        Check(text.Length == extracted, true);
        Check(text.Length + extracted, 32);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
