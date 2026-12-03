partial class Program
{
    private static partial int Scale(int value, int /*|*/factor);

    private static partial int Scale(int value, int factor)
    {
        return value * factor;
    }

    static void Main()
    {
        Check(Scale(4, 3), 12);
    }

    static void Check<T>(T actual, T expected)
    {
        if (!Equals(actual, expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
