class Program
{
    static string Name(string tax){return tax;}

    static void Main()
    {
        Check(Name("Ana"), "Ana");
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
