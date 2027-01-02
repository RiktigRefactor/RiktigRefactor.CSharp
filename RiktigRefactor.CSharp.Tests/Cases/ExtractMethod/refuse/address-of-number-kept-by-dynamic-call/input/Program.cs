using System;

public class Reader
{
    public void Read(ref int number) => Kept.Keep(in number);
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
        int number = 1;
        dynamic reader = new Reader();
        reader.Read(ref number);
        int sum = /*[*/Kept.SetThroughPointer() + number/*]*/;
        Console.WriteLine(sum);
        if (sum != 99)
            throw new Exception("write through pointer not seen: " + sum);
    }
}
