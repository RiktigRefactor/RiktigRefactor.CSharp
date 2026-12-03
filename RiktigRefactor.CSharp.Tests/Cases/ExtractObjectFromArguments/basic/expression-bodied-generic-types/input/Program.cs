using System.Collections.Generic;

class Program
{
    int /*|*/CountAll(IReadOnlyList<string> names, Dictionary<string, int> weights) => names.Count + weights.Count;

    static void Main()
    {
        var program = new Program();
        Check(program.CountAll(new List<string> { "a", "b" }, new Dictionary<string, int> { ["k"] = 1 }), 3);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
