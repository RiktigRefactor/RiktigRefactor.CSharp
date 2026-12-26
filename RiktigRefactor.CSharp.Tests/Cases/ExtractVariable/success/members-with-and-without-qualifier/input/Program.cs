using System;

class Program
{
    int total = 2;

    int Rounded()
    {
        var first = /*[*/total + Math.Abs(-1)/*]*/;
        var second = this.total + System.Math.Abs(-1);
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
