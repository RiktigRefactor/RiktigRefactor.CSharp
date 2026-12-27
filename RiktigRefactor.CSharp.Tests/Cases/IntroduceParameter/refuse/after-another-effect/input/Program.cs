class Program
{
    static int Count;

    static int Next()
    {
        Count++;
        return /*[*/Program.Count/*]*/;
    }

    static void Main()
    {
        Check(Next(), 1);
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
