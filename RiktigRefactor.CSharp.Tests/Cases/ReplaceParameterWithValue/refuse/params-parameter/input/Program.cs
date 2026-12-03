class Program
{
    static int Count(string label, params int[] /*|*/values)
    {
        return values.Length;
    }

    static void Main()
    {
        Check(Count("a", 1, 2), 2);
    }

    static void Check<T>(T actual, T expected)
    {
        if (!Equals(actual, expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
