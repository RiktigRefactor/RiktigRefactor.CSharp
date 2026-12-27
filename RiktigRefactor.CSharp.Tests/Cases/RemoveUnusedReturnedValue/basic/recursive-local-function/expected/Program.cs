class Program
{
    static int Sum(int count)
    {
        var sum = Add(count);
        return sum;

        int Add(int left)
        {
            if (left == 0)
            {
                return 0;
            }

            var below = Add(left - 1);
            return below + left;
        }
    }

    static void Main()
    {
        Check(Sum(4), 10);
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
