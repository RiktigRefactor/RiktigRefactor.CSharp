class Program
{
    static long Scale(long value, long /*|*/factor)
    {
        return value * factor;
    }

    static void Main()
    {
        Check(Scale(4, 3), 12L);
        Check(Scale(4, 3L), 12L);
    }

    static void Check<T>(T actual, T expected)
    {
        if (!Equals(actual, expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
