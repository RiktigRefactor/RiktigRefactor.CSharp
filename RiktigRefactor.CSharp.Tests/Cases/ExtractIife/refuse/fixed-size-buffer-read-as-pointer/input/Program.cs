using System;

unsafe struct Buffer
{
    public fixed int Items[1];
}

unsafe class Pointers
{
    public static int* Stored;

    public static int SetThroughPointer()
    {
        *Stored = 42;
        return 0;
    }

    public static int First(Buffer buffer) => buffer.Items[0];
}

class Program
{
    static void Main()
    {
        Buffer buffer = default;
        unsafe
        {
            Pointers.Stored = buffer.Items;
        }
        int sum = /*[*/Pointers.SetThroughPointer() + Pointers.First(buffer)/*]*/;
        Console.WriteLine(sum);
        if (sum != 42)
            throw new Exception("write through pointer not seen: " + sum);
    }
}
