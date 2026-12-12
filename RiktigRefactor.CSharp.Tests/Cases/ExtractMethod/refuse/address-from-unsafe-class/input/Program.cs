using System;
using System.Runtime.CompilerServices;

unsafe class Program
{
    static void* stored;

    static int SetThroughPointer()
    {
        Unsafe.AsRef<int>(stored) = 5;
        return 0;
    }

    static void Main()
    {
        int level = 1;
        stored = Unsafe.AsPointer(ref level);
        int sum = /*[*/SetThroughPointer() + level/*]*/;
        Console.WriteLine(sum);
        if (sum != 5)
        {
            throw new Exception("Expected sum 5 but was " + sum);
        }
    }
}
