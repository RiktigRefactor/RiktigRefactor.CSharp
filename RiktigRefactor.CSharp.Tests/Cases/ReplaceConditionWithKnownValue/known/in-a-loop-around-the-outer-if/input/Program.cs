class Program
{
    static int Sum(int count)
    {
        var sum = 0;
        while (count > 0)
        {
            if (count == 2)
            {
                sum += /*[*/count == 2/*]*/ ? 10 : 1;
            }

            count--;
        }

        return sum;
    }

    static void Main()
    {
        Check(Sum(3), 10);
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
