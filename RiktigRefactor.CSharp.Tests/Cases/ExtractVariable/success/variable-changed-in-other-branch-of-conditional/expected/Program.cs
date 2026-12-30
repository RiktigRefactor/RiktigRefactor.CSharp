using System;

class Program
{
    static int Grow(int size)
    {
        var extracted = size + 1;
        var grown = extracted < 5 ? size++ : extracted;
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
