using System;

class Program
{
    static void Main()
    {
        var number = 1;
        /*|*/number = 2;
        Increase();
        Check(number, 3);

        void Increase() => number++;
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
