class Program
{
    static int Pick(int count)
    {
        if (count == 1)
        {
            return /*[*/count/*]*/;
        }

        return 3;
    }

    static void Main()
    {
        Check(Pick(1), 1);
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
