class Program
{
    static int Clamp(int value, int limit)
    {
        if (value > limit)
        {
            value = limit;
        }
        else
        {
            value = value + 1;
        }
        return /*|*/value;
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
