class Program
{
    static string Describe<T>(T value)
    {
        return /*[*/typeof(T).Name/*]*/ + value;
    }

    static void Main()
    {
        Check(Describe(5), "Int325");
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
