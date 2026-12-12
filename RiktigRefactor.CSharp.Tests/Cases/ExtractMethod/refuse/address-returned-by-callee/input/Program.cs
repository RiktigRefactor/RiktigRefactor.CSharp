using System;

unsafe class Pointers
{
    public static int* Stored;

    public static int* AddressOf(ref int variable)
    {
        fixed (int* address = &variable)
            return address;
    }

    public static int SetThroughPointer()
    {
        *Stored = 42;
        return 0;
    }
}

class Program
{
    static void Main()
    {
        int level = 1;
        unsafe
        {
            Pointers.Stored = Pointers.AddressOf(ref level);
        }
        int sum = /*[*/Pointers.SetThroughPointer() + level/*]*/;
        Console.WriteLine(sum);
        if (sum != 42)
            throw new Exception("write through pointer not seen: " + sum);
    }
}
