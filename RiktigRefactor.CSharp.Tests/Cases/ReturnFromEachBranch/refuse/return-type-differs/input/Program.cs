class Program
{
    static long Pick(bool flag)
    {
        int result = 0;
        if (flag)
        {
            result = 1;
        }
        else
        {
            result = 2;
        }
        return /*|*/result;
    }
    static void Main()
    {
        Check(Pick(true), 1L);
        Check(Pick(false), 2L);
    }

    static void Check<T>(T actual, T expected)
    {
        if (!Equals(actual, expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
