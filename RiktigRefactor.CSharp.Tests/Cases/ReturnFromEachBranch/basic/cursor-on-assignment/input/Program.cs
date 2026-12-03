class Program
{
    static string Describe(int n)
    {
        string text = "unset";
        if (n < 0)
        {
            text = "negative";
        }
        else if (n == 0)
        {
            text = "zero";
        }
        else
        {
            /*|*/text = "positive";
        }
        return text;
    }
    static void Main()
    {
        Check(Describe(-1), "negative");
        Check(Describe(0), "zero");
        Check(Describe(1), "positive");
    }

    static void Check<T>(T actual, T expected)
    {
        if (!Equals(actual, expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
