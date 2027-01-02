using System;

struct Pixel
{
    public int X;
    public int Y;

    public Pixel(int x, int y)
    {
        X = x;
        Y = y;
    }

    public int Sum() => X + Y;
}

static unsafe class Kept
{
    static int* pointer;

    public static void Keep(ref int number)
    {
        fixed (int* address = &number)
            pointer = address;
    }

    public static void SetThroughPointer() => *pointer = 99;
}

class Program
{
    static void Main()
    {
        int other = 1;
        Kept.Keep(ref other);
        int x = 2;
        Pixel pixel = Extracted(x);
        pixel.X = 3;
        Kept.SetThroughPointer();
        Console.WriteLine($"{pixel.Sum()} {other}");
        if (pixel.Sum() != 7 || other != 99)
            throw new Exception(pixel.Sum() + " " + other);
    }

    private static Pixel Extracted(int x) => new Pixel(x, x * 2);
}
