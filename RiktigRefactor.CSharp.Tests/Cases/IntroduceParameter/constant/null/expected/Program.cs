class Program
{
    static string Name(string first, string last) => Join(first, last, null) ?? "none";

    static string? Join(string first, string? last, string? tax)
    {
        var middle = Middle(first);
        return middle == null ? tax : first + last;
    }

    static string? Middle(string first) => first.Length == 0 ? null : "m";

    static void Main()
    {
        Check(Name("", "b"), "none");
        Check(Name("a", "b"), "ab");
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
