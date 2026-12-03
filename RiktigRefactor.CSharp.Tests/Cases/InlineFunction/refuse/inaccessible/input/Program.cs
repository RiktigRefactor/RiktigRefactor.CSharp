class Geometry
{
    static readonly int Margin = 10;

    public static int Padded(int size) => size + Geometry.Margin;
}

class Program
{
    static void Main()
    {
        var result = Geometry./*|*/Padded(1);
        Check(result, 11);
    }

    static void Check(int actual, int expected)
    {
        if (actual != expected)
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
