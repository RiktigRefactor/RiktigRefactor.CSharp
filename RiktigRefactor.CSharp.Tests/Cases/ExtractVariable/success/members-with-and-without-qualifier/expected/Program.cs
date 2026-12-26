using System;

class Program
{
    int total = 2;

    int Rounded()
    {
        var extracted = total + Math.Abs(-1);
        var first = extracted;
        var second = extracted;
        return first + second;
    }

    static void Main() => Check(new Program().Rounded(), 6);

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
