// ATTACK a -
// ATTACK b -
// ATTACK c -
using System;
class P
{
    static int x = 100;
    static bool T(string s) { Console.WriteLine(s); return true; }
    static bool F(out int v) { v = 7; return true; }
    static void Main()
    {
        for (var i = 0; i < 2; i++)
            /*@a*/if (T("a") && F(out var x))
                Console.WriteLine("body " + x);
        x = 3;
        Console.WriteLine(x);
        if (x == 3) Console.WriteLine("then");
        else /*@b*/if (T("a") && F(out var x))
            Console.WriteLine("body " + x);
        x = 4;
        while (x++ < 6)
            /*@c*/if (T("a") && F(out var x))
                Console.WriteLine("body " + x);
        Console.WriteLine(P.x);
    }
}
