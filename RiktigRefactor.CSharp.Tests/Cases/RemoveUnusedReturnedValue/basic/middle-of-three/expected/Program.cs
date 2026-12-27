class Program
{
    static (int Low, long High) Range(int start)
    {
        var middle = start + 1;
        if (start < 0)
        {
            return (0, 0);
        }

        return (Low: start, High: start + 2);
    }

    static long Width(int start)
    {
        var (low, high) = Range(start);
        return high - low;
    }

    static void Main()
    {
        Check(Width(5), 2L);
        Check(Width(-1), 0L);
        Range(3);
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
