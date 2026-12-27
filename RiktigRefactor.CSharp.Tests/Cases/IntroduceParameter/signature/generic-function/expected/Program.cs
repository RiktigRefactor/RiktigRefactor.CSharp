class Program
{
    static string Describe<T>(T value, string tax)
    {
        return value + tax + typeof(T).Name;
    }

    static void Main()
    {
        Check(Describe(5, ":"), "5:Int32");
        Check(Describe<object>(5, ":"), "5:Object");
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
