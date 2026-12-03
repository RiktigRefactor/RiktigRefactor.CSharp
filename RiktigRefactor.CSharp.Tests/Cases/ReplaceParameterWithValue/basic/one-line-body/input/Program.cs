class Program
{
    static int Twice(int value, int /*|*/times) { return value * times; }

    static void Main()
    {
        Check(Twice(4, 2), 8);
    }

    static void Check<T>(T actual, T expected)
    {
        if (!Equals(actual, expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
