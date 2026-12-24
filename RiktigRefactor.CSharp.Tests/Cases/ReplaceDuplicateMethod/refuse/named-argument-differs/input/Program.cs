static class Geometry
{
    public static int /*keep:|*/Difference(int b, int a) => b - a;

    public static int /*|*/Subtract(int a, int b) => a - b;
}

class Program
{
    static void Main()
    {
        if (Geometry.Subtract(b: 1, a: 5) != 4)
        {
            throw new System.Exception("wrong difference");
        }
    }
}
