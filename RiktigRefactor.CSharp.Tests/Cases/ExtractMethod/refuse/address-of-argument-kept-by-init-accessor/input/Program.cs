using System;

struct P
{
    static unsafe P* saved;
    int x;

    public unsafe int X
    {
        readonly get => this.x;
        init
        {
            this.x = value;
            fixed (P* self = &this)
                saved = self;
        }
    }

    public static unsafe void SetThroughPointer()
    {
        if (saved->x == 1)
            saved->x = 99;
    }
}

class Program
{
    static void Main()
    {
        Show(/*[*/new P { X = 1 }/*]*/);
    }

    static void Show(in P p)
    {
        P.SetThroughPointer();
        Console.WriteLine(p.X);
        if (p.X != 99)
            throw new Exception("write through pointer not seen: " + p.X);
    }
}
