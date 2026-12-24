static class Geometry
{
    public static int /*keep:|*/Area(int width, int height) => width * height;

    public static int /*|*/Size(int width, int height) => width * height;
}

class Program
{
    static void Main()
    {
        if (Geometry.Size(height: 2, width: 3) != 6)
        {
            throw new System.Exception("wrong area");
        }
    }
}
