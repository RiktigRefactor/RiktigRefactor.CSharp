using System;

class Program
{
    static int Area(int width, int height)
    {
        var border = 1;
        return (width + border) * (height + border);
    }

    static int Room(int width)
    {
        var height = width + 1;
        var border = 1;
        width = (width + border) * (height + border);
        return width + height;
    }

    static void Main()
    {
        Check(Room(2), 15);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
