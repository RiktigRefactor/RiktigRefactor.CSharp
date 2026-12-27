class Program
{
    static string Name(string first, string tax, string end = "!")
    {
        return first + tax + end;
    }

    static void Main()
    {
        Check(Name("a", "-"), "a-!");
        Check(Name("b", "-", "?"), "b-?");
        Check(Name("c", end: ".", tax: "-"), "c-.");
        Check(Name(end: ".", first: "d", tax: "-"), "d-.");
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
