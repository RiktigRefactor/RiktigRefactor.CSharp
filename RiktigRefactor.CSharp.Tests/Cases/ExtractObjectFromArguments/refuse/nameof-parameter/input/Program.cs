class Program
{
    static string /*|*/Describe(int x, int y)
    {
        return nameof(x) + (x + y);
    }

    static void Main()
    {
        Check(Describe(1, 2), "x3");
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
