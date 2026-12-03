class Geometry
{
    public static int Area(int width, int height)
    {
        return width * height;
    }

    public int Scaled(Size size, int factor)
    {
        return Area(size.Width, size.Height) * factor;
    }
}

public record Size(int Width, int Height);
