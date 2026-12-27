class Program
{
    static System.Collections.Generic.IEnumerable<int> Upwards()
    {
        yield return /*[*/4/*]*/;
        yield return 5;
    }

    static void Main()
    {
        Check(string.Join(",", Upwards()), "4,5");
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
