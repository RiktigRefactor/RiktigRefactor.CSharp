class Program
{
    static int Sum(int[] numbers)
    {
        var sum = 0;
        foreach (var number in numbers)
        {
            switch (number)
            {
                case 1:
                    sum += 10;
                    if (number == 0)
                    {
                    }
                    else
                    {
                    }
                    break;
                default:
                    sum += number;
                    break;
            }
        }

        return sum;
    }

    static void Main()
    {
        Check(Sum([1, 2, 3]), 15);
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
