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
        P p = Make(1);
        Console.WriteLine(p.X);
        if (p.X != 1)
            throw new Exception("unexpected: " + p.X);
    }

    static P Make(int x)
    {
        return Extracted(x);
    }

    private static P Extracted(int x) => new P(x);
}
