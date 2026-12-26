using System;

class Program
{
    static readonly int Limit = Read();

    static int Read() => 5;

    static void Main()
    {
        var first = /*[*/Limit + 1/*]*/;
        Read();
        Check(first + Limit + 1, 12);
        Check(Program.Limit + 1, 6);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
