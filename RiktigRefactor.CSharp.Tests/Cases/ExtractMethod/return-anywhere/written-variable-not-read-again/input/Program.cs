using System;

class Program
{
    static int Sum(int[] numbers, bool isDouble)
    {
        var total = 0;
        foreach (var number in numbers)
        {
            if (isDouble)
            {
                /*[*/total = 2 * number;
                return total;/*]*/
            }

            total += number;
        }

        return total;
    }

    static void Main()
    {
        Check(Sum(new[] { 1, 5 }, false), 6);
        Check(Sum(new[] { 4, 5 }, true), 8);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
