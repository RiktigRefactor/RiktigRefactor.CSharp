using System;

class Program
{
    static void Main()
    {
        (int width, int height) size = ((Func<(int width, int height)>)(static () =>
        {
            var size = (width: 2, height: 3);
            return size;
        }))();
        Console.WriteLine(size.width * size.height);
        if (size.width * size.height != 6)
            throw new Exception("Wrong size");
    }
}
