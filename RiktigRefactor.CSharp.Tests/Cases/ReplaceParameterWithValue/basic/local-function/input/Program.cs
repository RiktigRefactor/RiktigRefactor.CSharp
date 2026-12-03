class Program
{
    static void Main()
    {
        int Plus(int left, int /*|*/right)
        {
            return left + right;
        }

        Check(Plus(1, 10), 11);
        Check(Plus(Plus(2, 10), 10), 22);
    }

    static void Check<T>(T actual, T expected)
    {
        if (!Equals(actual, expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
