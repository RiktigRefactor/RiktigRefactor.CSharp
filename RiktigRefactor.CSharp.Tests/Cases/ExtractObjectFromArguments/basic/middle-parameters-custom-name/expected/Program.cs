class Program
{
    static string Describe(string label, Size size, string suffix)
    {
        return label + ":" + size.Width * size.Height + suffix;
    }

    static void Main()
    {
        Check(Describe("area", new Size(2, 3), "!"), "area:6!");
        Check(Describe("big", new Size(10, 10), "?"), "big:100?");
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}

public record Size(int Width, int Height);
