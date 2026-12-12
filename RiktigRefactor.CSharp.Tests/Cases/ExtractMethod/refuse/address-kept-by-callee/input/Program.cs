using System;

unsafe class Pointers
{
    static int* stored;

    public static void Keep(ref int variable)
    {
        fixed (int* address = &variable)
            stored = address;
    }

    public static int SetThroughPointer()
    {
        *stored = 42;
        return 0;
    }
}

class Program
{
    static void Main()
    {
        int level = 1;
        Pointers.Keep(ref level);
        int sum = /*[*/Pointers.SetThroughPointer() + level/*]*/;
        Console.WriteLine(sum);
        if (sum != 42)
            throw new Exception("write through pointer not seen: " + sum);
    }
}
