class Program
{
    static string Name(string first, string end = "!")
    {
        return first + /*[*/"-"/*]*/ + end;
    }

    static void Main()
    {
        Check(Name("a"), "a-!");
        Check(Name("b", "?"), "b-?");
        Check(Name("c", end: "."), "c-.");
        Check(Name(end: ".", first: "d"), "d-.");
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
