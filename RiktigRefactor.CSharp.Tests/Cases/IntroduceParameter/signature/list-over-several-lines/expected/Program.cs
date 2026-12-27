class Program
{
    static string Name(
        string first, // given
        string last,
        string tax) // family
    {
        return first + tax + last;
    }

    static void Main()
    {
        Check(
            Name(
                "a",
                "b",
                " "), // both
            "a b");
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
