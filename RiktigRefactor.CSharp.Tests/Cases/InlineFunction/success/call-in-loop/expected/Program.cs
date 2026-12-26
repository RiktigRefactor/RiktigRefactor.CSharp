using System;

class Program
{
    static int Weight(int number)
    {
        int weight;
        if (number % 2 == 0)
        {
            weight = number;
        }
        else
        {
            weight = 1;
        }

        weight++;
        return weight;
    }

    static int Sum(int[] numbers)
    {
        var sum = 0;
        foreach (var each in numbers)
        {
            sum += each;
            int number = each;
            int weight;
            if (number % 2 == 0)
            {
                weight = number;
            }
            else
            {
                weight = 1;
            }

            weight++;
            var extra = weight;
            sum += extra;
        }

        return sum;
    }

    static void Main()
    {
        Check(Sum(new[] { 1, 2, 3 }), 13);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
