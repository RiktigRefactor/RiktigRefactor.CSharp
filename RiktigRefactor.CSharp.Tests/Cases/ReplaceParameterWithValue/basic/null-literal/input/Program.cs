class Program
{
    static string Label(string text, string? /*|*/prefix)
    {
        prefix ??= "none";
        return prefix + ":" + text;
    }

    static void Main()
    {
        Check(Label("a", null), "none:a");
        Check(Label("b", null), "none:b");
    }

    static void Check<T>(T actual, T expected)
    {
        if (!Equals(actual, expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
