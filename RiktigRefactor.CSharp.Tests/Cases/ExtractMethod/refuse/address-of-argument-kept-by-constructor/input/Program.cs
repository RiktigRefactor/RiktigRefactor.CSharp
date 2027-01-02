using System;

struct P
{
    static unsafe P* saved;
    public int X;

    public unsafe P(int x)
    {
        X = x;
        fixed (P* self = &this)
            saved = self;
    }

    public static unsafe int SetThroughPointer()
    {
        if (saved->X == 1)
            saved->X = 99;
        return 0;
    }
}

class Program
{
    static void Main()
    {
        Show(p: /*[*/new P(1)/*]*/, zero: P.SetThroughPointer());
    }

    static void Show(int zero, P p)
    {
        Console.WriteLine(zero);
        Console.WriteLine(p.X);
        if (p.X != 99)
            throw new Exception("write through pointer not seen: " + p.X);
    }
}
