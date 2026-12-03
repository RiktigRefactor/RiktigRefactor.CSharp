class Geometry
{
    public static int Perimeter(int width, int height) => 2 * (width + height);
}

class Program
{
    static void Main()
    {
        var w = 3;
        int width = w;
        int height = 4;
        var perimeter = 2 * (width + height);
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
