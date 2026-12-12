using System;

class Program
{
    static void Main()
    {
        (int width, int height) size = Extracted();
        Console.WriteLine(size.width * size.height);
        if (size.width * size.height != 6)
            throw new Exception("Wrong size");
    }

    private static (int width, int height) Extracted()
    {
        var size = (width: 2, height: 3);
        return size;
    }
}
