using System;

unsafe class Program
{
    static int* stored;

    static int SetThroughPointer()
    {
        *stored = 5;
        return 0;
    }

    static void Main()
    {
        int level = 1;
        stored = &level;
        int sum = /*[*/SetThroughPointer() + level/*]*/;
        Console.WriteLine(sum);
        if (sum != 5)
            throw new Exception("write through pointer not seen: " + sum);
    }
}
