class Program
{
    static (int Low, int Middle, long High) Range(int start)
    {
        var middle = start + 1;
        if (start < 0)
        {
            return (0, /*|*/middle, 0);
        }

        return (Low: start, Middle: middle, High: start + 2);
    }

    static long Width(int start)
    {
        var (low, middle, high) = Range(start);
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
