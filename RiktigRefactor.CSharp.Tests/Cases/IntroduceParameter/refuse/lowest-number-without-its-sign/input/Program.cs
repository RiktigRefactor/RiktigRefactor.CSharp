class Program
{
    static object Lowest()
    {
        return -/*[*/2147483648/*]*/;
    }

    static void Main()
    {
        Check(Lowest(), int.MinValue);
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
