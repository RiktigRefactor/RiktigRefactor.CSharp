class Program
{
    static long Offset(long start, long /*|*/delta)
    {
        return start + delta;
    }

    static void Main()
    {
        Check(Offset(10, -3), 7L);
        Check(Offset(20, -3), 17L);
    }

    static void Check<T>(T actual, T expected)
    {
        if (!Equals(actual, expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
