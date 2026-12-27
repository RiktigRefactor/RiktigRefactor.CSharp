class Program
{
    static int Sum(int count)
    {
        var (depth, sum) = Add(count);
        return sum;

        (int, int) Add(int left)
        {
            if (left == 0)
            {
                return (0, 0);
            }

            var (deeper, below) = Add(left - 1);
            return (/*|*/left, below + left);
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
