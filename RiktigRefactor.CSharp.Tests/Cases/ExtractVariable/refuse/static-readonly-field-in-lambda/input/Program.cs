using System;

class Program
{
    static Func<int> later;

    static readonly int Limit = Read();

    static int Read()
    {
        var before = /*[*/Limit + 1/*]*/;
        later = () => Limit + 1;
        return before + 4;
    }

    static void Main() => Check(later(), 6);

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
