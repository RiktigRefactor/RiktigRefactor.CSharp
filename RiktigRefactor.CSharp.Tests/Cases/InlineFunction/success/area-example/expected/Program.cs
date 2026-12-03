class Program
{
    static int Area(int width, int height)
    {
        return width * height;
    }

    static int Room(int w, int h)
    {
        int width = w + 1;
        int height = h;
        return (width * height) * 2;
    }

    static void Main()
    {
        Check(Room(2, 5), 30);
    }

    static void Check(int actual, int expected)
    {
        if (actual != expected)
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
