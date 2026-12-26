using System;

class Program
{
    static void Main()
    {
        var size = 1;
        void Grow()
        {
            size++;
        }

        Check(/*[*/size + 1/*]*/, 2);
        Grow();
        Check(size + 1, 3);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
