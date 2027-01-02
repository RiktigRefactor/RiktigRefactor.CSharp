using System;

struct P
{
    static unsafe P* saved;
    int x;

    public unsafe P(int x)
    {
        this.x = x;
        fixed (P* self = &this)
            saved = self;
    }

    public static unsafe int ReadThroughPointer() => saved->x;
}

class Program
{
    static void Main()
    {
        /*[*/P p = new P(1);/*]*/
        int read = Overwrite(5) + P.ReadThroughPointer();
        Console.WriteLine(read);
        if (read != 1)
            throw new Exception("the struct does not exist any more: " + read);
    }

    static unsafe int Overwrite(int depth)
    {
        int* numbers = stackalloc int[64];
        for (int i = 0; i < 64; i++)
            numbers[i] = 7;
        return depth == 0 ? numbers[0] - 7 : Overwrite(depth - 1);
    }
}
