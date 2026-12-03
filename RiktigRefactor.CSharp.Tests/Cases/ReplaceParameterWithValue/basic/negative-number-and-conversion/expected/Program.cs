class Program
{
    static long Offset(long start)
    {
        long delta = -3;
        return start + delta;
    }

    static void Main()
    {
        Check(Offset(10), 7L);
        Check(Offset(20), 17L);
    }

    static void Check<T>(T actual, T expected)
    {
        if (!Equals(actual, expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
