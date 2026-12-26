using System;

class Program
{
    static int Twice(int number)
    {
        return number * 2;
    }

    static int Run()
    {
        Func<int, int> twice = Twice;
        return /*|*/Twice(4) + twice(1);
    }

    static void Main()
    {
        Check(Run(), 10);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
