using System;

unsafe struct Cell
{
    public static int* Stored;

    public int Value;

    public void Keep()
    {
        fixed (int* address = &this.Value)
            Stored = address;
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
        Cell cell = new Cell { Value = 1 };
        cell.Keep();
        int sum = /*[*/Cell.SetThroughPointer() + cell.Value/*]*/;
        Console.WriteLine(sum);
        if (sum != 42)
            throw new Exception("write through pointer not seen: " + sum);
    }
}
