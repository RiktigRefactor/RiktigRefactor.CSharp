class Program
{
    static int Rate
    {
        get { return /*[*/5/*]*/; }
    }

    static void Main()
    {
        Check(Rate, 5);
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
