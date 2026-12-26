using System;

class Program
{
    static int total = 7;

    static int Sum(int number)
    {
        var total = number + 1;
        return total;
    }

    static int Run()
    {
        var sum = /*|*/Sum(1);
        return sum + total;
    }

    static void Main()
    {
        Check(Run(), 9);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
