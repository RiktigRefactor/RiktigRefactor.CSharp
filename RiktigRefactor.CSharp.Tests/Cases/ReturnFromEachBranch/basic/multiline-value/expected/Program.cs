class Program
{
    static string Label(int n)
    {
        string label;
        if (n > 0)
        {
            return "positive"
                + " number";
        }
        else
        {
            return string.Join(
                " ",
                "not", "positive"); // trailing comment stays with the statement
        }
    }
    static void Main()
    {
        Check(Label(1), "positive number");
        Check(Label(0), "not positive");
    }

    static void Check<T>(T actual, T expected)
    {
        if (!Equals(actual, expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
