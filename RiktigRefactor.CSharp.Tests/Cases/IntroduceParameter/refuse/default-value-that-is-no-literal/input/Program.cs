class Program
{
    static int Total()
    {
        return /*[*/System.Environment.ProcessorCount/*]*/;
    }

    static void Main()
    {
        Check(Total() > 0, true);
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
