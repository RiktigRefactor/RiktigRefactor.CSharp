using System;

class Program
{
    static int Down(int number)
    {
        var next = number > 0 ? Down(number - 1) : 0;
        return next;
    }

    static int Run()
    {
        return /*|*/Down(3);
    }

    static void Main()
    {
        Check(Run(), 0);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
