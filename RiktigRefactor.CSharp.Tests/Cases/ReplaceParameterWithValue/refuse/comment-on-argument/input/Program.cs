class Program
{
    static int Scale(int value, int /*|*/factor)
    {
        return value * factor;
    }

    static void Main()
    {
        Check(Scale(4, /* triple */ 3), 12);
    }

    static void Check<T>(T actual, T expected)
    {
        if (!Equals(actual, expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
