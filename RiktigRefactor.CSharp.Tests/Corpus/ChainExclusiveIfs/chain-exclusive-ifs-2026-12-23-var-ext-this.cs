// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
using System;
static class X
{
    public static int fld;
    public static void E0(this int v)
    {
        /*@a*/if (v == 1)
        {
            Console.WriteLine("E0 first");
            fld = 2;
        }
        if (v == 2)
        {
            Console.WriteLine("E0 second");
        }
    }
    public static void E1(params int[] vs)
    {
        foreach (var v in vs)
        {
            /*@b*/if (v == 1)
            {
                Console.WriteLine("E1 first");
                vs[0] = 2;
            }
            if (v == 2)
            {
                Console.WriteLine("E1 second");
            }
        }
    }
    public static void E2(int[] vs)
    {
        /*@c*/if (vs[0] == 1)
        {
            Console.WriteLine("E2 first");
            vs[0] = 2;
        }
        if (vs[0] == 2)
        {
            Console.WriteLine("E2 second");
        }
    }
    public static void E3((int v, int w) t)
    {
        var (v, w) = t;
        /*@d*/if (v == 1)
        {
            Console.WriteLine("E3 first");
            t.v = 2;
        }
        if (v == 2)
        {
            Console.WriteLine("E3 second");
        }
    }
}
class P
{
    static void Main()
    {
        X.fld = 1; X.fld.E0(); X.E1(1, 5); X.E2(new[] { 1 }); X.E3((1, 2));
    }
}
