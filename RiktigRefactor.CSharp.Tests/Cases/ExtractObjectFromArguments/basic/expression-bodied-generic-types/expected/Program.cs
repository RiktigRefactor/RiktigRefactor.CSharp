using System.Collections.Generic;

class Program
{
    int CountAll(Inputs inputs) => inputs.Names.Count + inputs.Weights.Count;

    static void Main()
    {
        var program = new Program();
        Check(program.CountAll(new Inputs(new List<string> { "a", "b" }, new Dictionary<string, int> { ["k"] = 1 })), 3);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}

public record Inputs(IReadOnlyList<string> Names, Dictionary<string, int> Weights);
