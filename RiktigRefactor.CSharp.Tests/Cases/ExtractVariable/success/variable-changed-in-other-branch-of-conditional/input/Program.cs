using System;

class Program
{
    static int Grow(int size)
    {
        var grown = /*[*/size + 1/*]*/ < 5 ? size++ : size + 1;
        return (grown * 100) + size;
    }

    static void Main()
    {
        Check(Grow(2), 203);
        Check(Grow(7), 807);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
