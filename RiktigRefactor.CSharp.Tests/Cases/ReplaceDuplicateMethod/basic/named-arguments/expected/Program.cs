static class Geometry
{
    public static int Area(int width, int height) => width * height;
}

class Program
{
    static void Main()
    {
        if (Geometry.Area(height: 2, width: 3) != 6)
        {
            throw new System.Exception("wrong area");
        }
    }
}
