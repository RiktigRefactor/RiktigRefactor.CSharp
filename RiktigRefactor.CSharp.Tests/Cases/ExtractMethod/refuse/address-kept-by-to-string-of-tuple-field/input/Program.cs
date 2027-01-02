using System;

struct Label
{
    public int Size;

    public readonly override string ToString()
    {
        Kept.Keep(in this.Size);
        return "label";
    }
}

struct Point
{
    public (Label Label, int X) Parts;
}

static unsafe class Kept
{
    static int* pointer;

    public static void Keep(ref readonly int number)
    {
        fixed (int* address = &number)
            pointer = address;
    }

    public static int SetThroughPointer()
    {
        *pointer = 99;
        return 0;
    }
}

class Program
{
    static void Main()
    {
        Point point = new Point { Parts = (new Label { Size = 1 }, 2) };
        Console.WriteLine(point.Parts.ToString());
        int sum = /*[*/Kept.SetThroughPointer() + point.Parts.Label.Size/*]*/;
        Console.WriteLine(sum);
        if (sum != 99)
            throw new Exception("write through pointer not seen: " + sum);
    }
}
