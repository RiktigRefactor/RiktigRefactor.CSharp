class Program
{
    static System.Collections.Generic.IEnumerable<int> Upwards(int tax)
    {
        yield return tax;
        yield return 5;
    }

    static void Main()
    {
        Check(string.Join(",", Upwards(4)), "4,5");
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
