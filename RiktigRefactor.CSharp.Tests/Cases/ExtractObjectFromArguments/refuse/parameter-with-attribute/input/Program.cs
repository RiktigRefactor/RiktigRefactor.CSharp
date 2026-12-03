class Program
{
    static int /*|*/Twice([System.Diagnostics.CodeAnalysis.DisallowNull] string? x, int y)
    {
        return x!.Length + y;
    }

    static void Main()
    {
        Check(Twice("ab", 1), 3);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
