class Program
{
    static bool IsFive(int count) => count is /*[*/5/*]*/;

    static void Main()
    {
        Check(IsFive(5), true);
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
