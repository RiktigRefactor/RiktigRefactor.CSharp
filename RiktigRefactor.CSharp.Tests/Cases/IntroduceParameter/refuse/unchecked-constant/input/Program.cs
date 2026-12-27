class Program
{
    static int Lowest()
    {
        unchecked
        {
            return /*[*/int.MaxValue + 1/*]*/;
        }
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
