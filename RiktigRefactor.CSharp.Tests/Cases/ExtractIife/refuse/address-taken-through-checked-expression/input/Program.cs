using System;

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
        ref int alias = ref unchecked((checked(number)));
        Kept.Keep(in alias);
        int sum = /*[*/Kept.SetThroughPointer() + number/*]*/;
        Console.WriteLine(sum);
        if (sum != 99)
            throw new Exception("write through pointer not seen: " + sum);
    }
}
