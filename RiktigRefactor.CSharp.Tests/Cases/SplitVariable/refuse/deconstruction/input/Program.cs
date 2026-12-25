using System;

class Program
{
    static void Main()
    {
        int number = 1, other = 3;
        /*|*/number = 2;
        (number, other) = (other, number);
        Check(number, 3);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
