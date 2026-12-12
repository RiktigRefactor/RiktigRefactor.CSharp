using System;

unsafe class Pointers
{
    public static int* Stored;

    public static int SetThroughPointer()
    {
        *Stored = 42;
        return 0;
    }
}

unsafe class Marker
{
    public static int operator +(in int variable, Marker marker)
    {
        fixed (int* address = &variable)
            Pointers.Stored = address;
        return 0;
    }
}

class Program
{
    static void Main()
    {
        int level = 1;
        _ = level + new Marker();
        int sum = /*[*/Pointers.SetThroughPointer() + level/*]*/;
        Console.WriteLine(sum);
        if (sum != 42)
            throw new Exception("write through pointer not seen: " + sum);
    }
}
