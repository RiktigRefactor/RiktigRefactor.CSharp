using System;

class Program
{
    static (int /*|*/Width, int Height) Size() => (2, 3);

    static void Main()
    {
        Check(Size().Width, 2);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
