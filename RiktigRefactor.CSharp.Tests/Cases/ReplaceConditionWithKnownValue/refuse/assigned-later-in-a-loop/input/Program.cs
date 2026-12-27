class Program
{
    static int Sum(int count)
    {
        var sum = 0;
        if (count == 1)
        {
            for (var round = 0; round < 2; round++)
            {
                sum += /*[*/count == 1/*]*/ ? 1 : 10;
                count = 5;
            }
        }

        return sum;
    }

    static void Main()
    {
        Check(Sum(1), 11);
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
