class Program
{
    static string Show(long value) => "long";

    static string Show(int value, int /*|*/unused)
    {
        return "int";
    }

    static void Main()
    {
        Check(Show(1, 0), "int");
        Check(Show(1), "long");
    }

    static void Check<T>(T actual, T expected)
    {
        if (!Equals(actual, expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
