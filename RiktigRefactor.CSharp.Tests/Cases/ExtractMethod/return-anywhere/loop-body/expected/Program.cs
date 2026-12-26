using System;

class Program
{
    static int Find(int[] numbers, int limit)
    {
        foreach (var number in numbers)
        {
            if (number > limit)
            {
                return Extracted(number);
            }
        }

        return -1;
    }

    private static int Extracted(int number)
    {
        if (number > 100)
        {
            return 100;
        }

        return number;
    }

    static void Main()
    {
        Check(Find(new[] { 1, 5, 9 }, 4), 5);
        Check(Find(new[] { 1, 500 }, 4), 100);
        Check(Find(new[] { 1 }, 4), -1);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
