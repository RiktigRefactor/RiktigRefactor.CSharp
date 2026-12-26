using System;

class Program
{
    static int Read(string name) => name.Length;

    static void Main()
    {
        var extracted = Read("ab");
        var sum = extracted;
        sum += extracted;
        Check(sum, 4);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
