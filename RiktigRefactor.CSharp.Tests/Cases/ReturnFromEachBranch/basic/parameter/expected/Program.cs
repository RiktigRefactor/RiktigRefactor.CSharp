class Program
{
    static int Clamp(int value, int limit)
    {
        if (value > limit)
        {
            return limit;
        }
        else
        {
            return value + 1;
        }
    }
    static void Main()
    {
        Check(Clamp(9, 5), 5);
        Check(Clamp(3, 5), 4);
    }

    static void Check<T>(T actual, T expected)
    {
        if (!Equals(actual, expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
