class Geometry
{
    public static int Perimeter(int width, int height) => 2 * (width + height);
}

class Program
{
    static void Main()
    {
        var w = 3;
        var perimeter = Geometry./*|*/Perimeter(w, 4);
        Check(perimeter, 14);
    }

    static void Check(int actual, int expected)
    {
        if (actual != expected)
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
