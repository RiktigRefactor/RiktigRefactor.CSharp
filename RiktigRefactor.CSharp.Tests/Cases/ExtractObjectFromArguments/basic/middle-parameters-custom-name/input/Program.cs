class Program
{
    static string /*|*/Describe(string label, int width, int height, string suffix)
    {
        return label + ":" + width * height + suffix;
    }

    static void Main()
    {
        Check(Describe("area", 2, 3, "!"), "area:6!");
        Check(Describe("big", 10, 10, "?"), "big:100?");
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
