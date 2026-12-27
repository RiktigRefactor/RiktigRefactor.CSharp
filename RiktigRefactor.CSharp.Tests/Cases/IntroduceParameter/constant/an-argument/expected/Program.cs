class Program
{
    static string Join(int first, string separator, out int count)
    {
        count = 2;
        return first + separator;
    }

    static string Both(int first, string tax)
    {
        return Join(first, tax, count: out var count) + count;
    }

    static void Main()
    {
        Check(Both(1, ", "), "1, 2");
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
