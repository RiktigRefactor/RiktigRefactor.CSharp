using System;

class Program
{
    static int Half(int size)
    {
        if (size > 2)
        {
            return /*[*/size / 2/*]*/;
        }
        else
        {
            return (size / 2) + 1;
        }
    }

    static void Main() => Check(Half(1) + Half(4), 3);

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
