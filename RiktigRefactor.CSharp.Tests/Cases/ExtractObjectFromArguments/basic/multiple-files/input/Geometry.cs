class Geometry
{
    public static int Area(int width, int height)
    {
        return width * height;
    }

    public int /*|*/Scaled(int width, int height, int factor)
    {
        return Area(width, height) * factor;
    }
}
