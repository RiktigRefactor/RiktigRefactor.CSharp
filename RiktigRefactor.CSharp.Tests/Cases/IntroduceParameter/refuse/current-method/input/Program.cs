class Program
{
    static string Total()
    {
        return /*[*/System.Reflection.MethodBase.GetCurrentMethod()!/*]*/.Name;
    }

    static void Main()
    {
        Check(Total(), "Total");
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
