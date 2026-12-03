class Program
{
    static long Widen(bool small, int number)
    {
        long result = 0;
        if (small)
        {
            result = number;
        }
        else
        {
            result = number * 1000L;
        }
        return /*|*/result;
    }
    static void Main()
    {
        Check(Widen(true, 7), 7L);
        Check(Widen(false, 7), 7000L);
    }

    static void Check<T>(T actual, T expected)
    {
        if (!Equals(actual, expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
