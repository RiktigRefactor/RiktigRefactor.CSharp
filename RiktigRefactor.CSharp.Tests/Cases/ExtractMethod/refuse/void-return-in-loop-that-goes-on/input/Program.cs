using System;

class Program
{
    static int count;

    static void Run(int[] numbers)
    {
        foreach (var number in numbers)
        {
            /*[*/if (number < 0)
            {
                return;
            }

            count += number;/*]*/
        }
    }

    static int Total(int[] numbers)
    {
        Run(numbers);
        return count;
    }

    static void Main()
    {
        Check(Total(new[] { 1, 2, -1, 9 }), 3);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
