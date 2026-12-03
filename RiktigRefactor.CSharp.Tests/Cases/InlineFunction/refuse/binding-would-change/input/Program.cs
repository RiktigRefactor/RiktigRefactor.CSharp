class Geometry
{
    const int Margin = 10;

    public static int Padded(int size) => size + Margin;
}

class Program
{
    const int Margin = 100;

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
