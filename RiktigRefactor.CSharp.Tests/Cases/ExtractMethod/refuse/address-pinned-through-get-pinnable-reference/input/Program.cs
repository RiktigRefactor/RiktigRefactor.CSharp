using System;

struct Cell
{
    public int Value;

    [System.Diagnostics.CodeAnalysis.UnscopedRef]
    public ref int GetPinnableReference() => ref this.Value;
}

unsafe class Pointers
{
    public static int* Stored;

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
        Cell cell = new Cell { Value = 1 };
        unsafe
        {
            fixed (int* address = cell)
                Pointers.Stored = address;
        }
        int sum = /*[*/Pointers.SetThroughPointer() + cell.Value/*]*/;
        Console.WriteLine(sum);
        if (sum != 42)
            throw new Exception("write through pointer not seen: " + sum);
    }
}
