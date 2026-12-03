class Program
{
    static int Twice(int n)
    {
        var result = n * 2;
        return /*|*/result;
    }
    static void Main()
    {
        Check(Twice(4), 8);
    }

    static void Check<T>(T actual, T expected)
    {
        if (!Equals(actual, expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
