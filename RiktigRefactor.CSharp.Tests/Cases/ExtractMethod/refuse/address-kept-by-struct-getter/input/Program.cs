using System;

struct P
{
    int x;
    static unsafe P* saved;

    public P(int x) => this.x = x;

    public unsafe int X
    {
        get
        {
            fixed (P* self = &this)
            {
                if (saved == null)
                    saved = self;
            }

            return this.x;
        }
    }

    public static unsafe void Poke() => saved->x = 99;
}

class Program
{
    static void Main()
    {
        P p = new P(1);
        int before = p.X;
        /*[*/int first = p.X;
        P.Poke();
        int second = p.X;/*]*/
        Console.WriteLine($"{before} {first} {second}");
        if (first != 1 || second != 99)
            throw new Exception("write through pointer not seen: " + second);
    }
}
