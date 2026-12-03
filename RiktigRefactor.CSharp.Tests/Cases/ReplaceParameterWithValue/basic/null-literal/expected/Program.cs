class Program
{
    static string Label(string text)
    {
        string? prefix = null;
        prefix ??= "none";
        return prefix + ":" + text;
    }

    static void Main()
    {
        Check(Label("a"), "none:a");
        Check(Label("b"), "none:b");
    }

    static void Check<T>(T actual, T expected)
    {
        if (!Equals(actual, expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
