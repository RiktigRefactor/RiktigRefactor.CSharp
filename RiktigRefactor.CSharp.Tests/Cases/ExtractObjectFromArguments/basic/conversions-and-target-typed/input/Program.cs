class Program
{
    static string /*|*/Show(long amount, double ratio, string? note)
    {
        return amount + "/" + ratio + "/" + (note ?? "none");
    }

    static void Main()
    {
        Check(Show(1, 2, null), "1/2/none");
        Check(Show('a', 3, "x"), "97/3/x");
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
