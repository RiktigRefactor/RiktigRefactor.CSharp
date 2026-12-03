partial class Program
{
    private static partial int /*|*/Twice(int x, int y);

    static void Main()
    {
        Check(Twice(1, 2), 6);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}

partial class Program
{
    private static partial int Twice(int x, int y)
    {
        return (x + y) * 2;
    }
}
