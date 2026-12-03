class Program
{
    static int /*|*/Measure(int x, System.Span<int> items)
    {
        return x + items.Length;
    }

    static void Main()
    {
        Check(Measure(1, new int[3]), 4);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
