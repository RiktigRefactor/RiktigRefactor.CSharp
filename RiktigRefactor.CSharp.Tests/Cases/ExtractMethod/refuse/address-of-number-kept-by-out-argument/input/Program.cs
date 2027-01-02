using System;

class Reader
{
    public static void Read(out int number)
    {
        number = 1;
        Kept.Keep(in number);
    }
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
        Reader.Read(out var number);
        int sum = /*[*/Kept.SetThroughPointer() + number/*]*/;
        Console.WriteLine(sum);
        if (sum != 99)
            throw new Exception("write through pointer not seen: " + sum);
    }
}
