static class Geometry
{
    public static int Area(int width, int height)
    {
        return Extracted(width, height);
    }

    private static int Extracted(int width, int height) => width * height;
}

class Program
{
    static void Main()
    {
        if (Geometry.Area(3, 4) != 12)
        {
            throw new System.Exception("The area should be 12.");
        }
    }
}
